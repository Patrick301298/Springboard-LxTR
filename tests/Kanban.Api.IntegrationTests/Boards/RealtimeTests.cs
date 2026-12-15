using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Channels;
using Kanban.Api.IntegrationTests.Infrastructure;
using Kanban.Api.Realtime;
using Kanban.Application.Auth;
using Kanban.Application.Boards;
using Kanban.Application.Invites;
using Kanban.Application.Realtime.CreateTicket;
using Kanban.Domain.Boards;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;

namespace Kanban.Api.IntegrationTests.Boards;

public sealed class RealtimeTests(ApiFixture fixture) : ApiTest(fixture)
{
    private readonly ApiFixture _fixture = fixture;

    [Fact]
    public async Task Other_members_are_told_about_a_change_with_its_mutation_id()
    {
        var (owner, boardId) = await CreateOwnedBoardAsync();
        var viewer = await RegisterAndLoginAsync();
        await AddMemberAsync(boardId, viewer, BoardRole.Viewer);
        await using var watcher = await WatchAsync(viewer, boardId);
        var mutationId = Guid.NewGuid();

        await RenameBoardAsync(owner, boardId, "Tên mới", mutationId.ToString());

        Assert.Equal(new BoardChangedMessage(boardId, mutationId), await watcher.NextAsync());
    }

    [Fact]
    public async Task Mutation_id_that_is_not_a_guid_is_not_passed_on()
    {
        var (owner, boardId) = await CreateOwnedBoardAsync();
        await using var watcher = await WatchAsync(owner, boardId);

        await RenameBoardAsync(owner, boardId, "Tên mới", "<script>");

        Assert.Equal(new BoardChangedMessage(boardId, null), await watcher.NextAsync());
    }

    [Fact]
    public async Task Failed_commands_reads_and_other_boards_are_silent()
    {
        var (owner, boardId) = await CreateOwnedBoardAsync();
        var otherBoardId = await CreateBoardAsync(owner);
        await using var watcher = await WatchAsync(owner, boardId);

        await SendAsync(HttpMethod.Patch, $"/boards/{boardId}", owner, new { name = "" });
        await GetBoardAsync(owner, boardId);
        await CreateListAsync(owner, otherBoardId);

        // Không chờ "một lúc xem có gì tới không": tin nhắn tới theo thứ tự, nên nếu các việc trên có báo
        // thì tin đó phải đứng trước tin này.
        var mutationId = Guid.NewGuid();
        await RenameBoardAsync(owner, boardId, "Tên mới", mutationId.ToString());
        Assert.Equal(mutationId, (await watcher.NextAsync()).ClientMutationId);
    }

    [Fact]
    public async Task Joining_by_link_is_announced()
    {
        var (owner, boardId) = await CreateOwnedBoardAsync();
        var response = await SendAsync(HttpMethod.Post, $"/boards/{boardId}/invite", owner, new { role = "editor" });
        var invite = await ReadAsync<InviteDto>(response, HttpStatusCode.Created);
        await using var watcher = await WatchAsync(owner, boardId);

        await SendAsync(HttpMethod.Post, $"/invites/{invite.Token}/accept", await RegisterAndLoginAsync(), new { });

        Assert.Equal(boardId, (await watcher.NextAsync()).BoardId);
    }

    [Fact]
    public async Task Outsider_cannot_watch_a_board()
    {
        var (_, boardId) = await CreateOwnedBoardAsync();
        var outsider = await RegisterAndLoginAsync();
        await using var connection = await ConnectAsync(await GetTicketAsync(outsider));

        Assert.False(await connection.InvokeAsync<bool>("JoinBoard", boardId, Ct));
        Assert.False(await connection.InvokeAsync<bool>("JoinBoard", Guid.NewGuid(), Ct));
    }

    [Fact]
    public async Task Hub_accepts_only_tickets()
    {
        var user = await RegisterAndLoginAsync();

        await Assert.ThrowsAnyAsync<Exception>(() => ConnectAsync(user.AccessToken));
        await Assert.ThrowsAnyAsync<Exception>(() => ConnectAsync(""));

        // Đối chứng: cùng cách kết nối đó, ticket thì được nhận.
        await using var connection = await ConnectAsync(await GetTicketAsync(user));
        Assert.Equal(HubConnectionState.Connected, connection.State);
    }

    [Fact]
    public async Task Ticket_cannot_call_the_api()
    {
        var ticket = await GetTicketAsync(await RegisterAndLoginAsync());

        Assert.Equal(HttpStatusCode.Unauthorized, (await GetMeAsync(ticket)).StatusCode);
    }

    [Fact]
    public async Task Ticket_requires_login() =>
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            (await SendAsync(HttpMethod.Post, "/realtime/ticket", null)).StatusCode);

    /// <summary>Quên interface này thì không có lỗi nào hiện ra, chỉ là người khác không thấy thay đổi.</summary>
    [Fact]
    public void Every_command_on_a_board_is_announced()
    {
        // Link mời chỉ chủ board thấy, và chỉ khi mở hộp thoại chia sẻ.
        string[] silent = ["CreateInviteCommand", "DeleteInviteCommand"];

        var missing = typeof(IBoardRequest).Assembly.GetTypes()
            .Where(type => type is { IsClass: true } && type.IsAssignableTo(typeof(IBoardRequest)))
            .Where(type => type.Name.EndsWith("Command") && !type.IsAssignableTo(typeof(IBoardCommand)))
            .Select(type => type.Name)
            .Order();

        Assert.Equal(silent, missing);
    }

    private async Task<(AuthResult Owner, Guid BoardId)> CreateOwnedBoardAsync()
    {
        var owner = await RegisterAndLoginAsync();
        return (owner, await CreateBoardAsync(owner));
    }

    private async Task RenameBoardAsync(AuthResult user, Guid boardId, string name, string mutationId)
    {
        using var request = new HttpRequestMessage(HttpMethod.Patch, $"/boards/{boardId}")
        {
            Content = JsonContent.Create(new { name })
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", user.AccessToken);
        request.Headers.Add("X-Client-Mutation-Id", mutationId);

        var response = await Client.SendAsync(request, Ct);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    private async Task<string> GetTicketAsync(AuthResult user)
    {
        var response = await SendAsync(HttpMethod.Post, "/realtime/ticket", user);
        return (await ReadAsync<RealtimeTicketDto>(response, HttpStatusCode.OK)).Token;
    }

    /// <summary>Kết nối giống trình duyệt: thẳng WebSocket, token nằm trên URL.</summary>
    private async Task<HubConnection> ConnectAsync(string token)
    {
        var server = _fixture.Factory.Server;
        var connection = new HubConnectionBuilder()
            .WithUrl(new Uri(server.BaseAddress, $"{BoardHub.Path}?access_token={token}"), options =>
            {
                options.SkipNegotiation = true;
                options.Transports = HttpTransportType.WebSockets;
                options.WebSocketFactory = async (context, cancellationToken) =>
                    await server.CreateWebSocketClient().ConnectAsync(context.Uri, cancellationToken);
            })
            .Build();

        await connection.StartAsync(Ct);
        return connection;
    }

    private async Task<Watcher> WatchAsync(AuthResult user, Guid boardId)
    {
        var connection = await ConnectAsync(await GetTicketAsync(user));
        var watcher = new Watcher(connection);
        Assert.True(await connection.InvokeAsync<bool>("JoinBoard", boardId, Ct));
        return watcher;
    }

    private sealed class Watcher : IAsyncDisposable
    {
        private readonly HubConnection _connection;
        private readonly Channel<BoardChangedMessage> _messages = Channel.CreateUnbounded<BoardChangedMessage>();

        public Watcher(HubConnection connection)
        {
            _connection = connection;
            connection.On<BoardChangedMessage>(
                nameof(IBoardClient.BoardChanged), message => _messages.Writer.TryWrite(message));
        }

        public Task<BoardChangedMessage> NextAsync() =>
            _messages.Reader.ReadAsync(Ct).AsTask().WaitAsync(TimeSpan.FromSeconds(10), Ct);

        public ValueTask DisposeAsync() => _connection.DisposeAsync();
    }
}

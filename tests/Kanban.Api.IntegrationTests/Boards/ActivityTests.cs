using System.Net;
using Kanban.Api.IntegrationTests.Infrastructure;
using Kanban.Application.Activities;
using Kanban.Application.Activities.ListActivities;
using Kanban.Application.Auth;
using Kanban.Application.Common.Interfaces;
using Kanban.Application.Invites;
using Kanban.Application.Labels;
using Kanban.Domain.Boards;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kanban.Api.IntegrationTests.Boards;

public sealed class ActivityTests(ApiFixture fixture) : ApiTest(fixture)
{
    private readonly ApiFixture _fixture = fixture;

    /// <summary>Làm mỗi thao tác một lần, rồi so cả loại lẫn nội dung của từng dòng.</summary>
    [Fact]
    public async Task Every_change_leaves_one_readable_line()
    {
        var owner = await RegisterAndLoginAsync();
        var member = await RegisterAndLoginAsync();
        var guest = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var board = $"/boards/{boardId}";

        await OkAsync(owner, HttpMethod.Patch, board, new { name = "Dự án" });
        var todo = await CreateListAsync(owner, boardId, "Cần làm");
        var done = await CreateListAsync(owner, boardId, "Xong");
        await OkAsync(owner, HttpMethod.Patch, $"{board}/lists/{todo.Id}", new { name = "Sẽ làm" });

        var card = await CreateCardAsync(owner, boardId, todo.Id, "Viết CV");
        var cardUrl = $"{board}/cards/{card.Id}";
        await OkAsync(owner, HttpMethod.Put, cardUrl,
            new { title = "Viết CV mới", description = "Mô tả", dueDate = "2026-12-31", version = card.Version });
        await OkAsync(owner, HttpMethod.Post, $"{cardUrl}/move", new { listId = done.Id });

        await OkAsync(owner, HttpMethod.Post, $"{board}/members", new { email = member.User.Email, role = "viewer" });
        await OkAsync(owner, HttpMethod.Patch, $"{board}/members/{member.User.Id}", new { role = "editor" });
        await OkAsync(owner, HttpMethod.Put, $"{cardUrl}/assignees/{member.User.Id}");
        await OkAsync(owner, HttpMethod.Delete, $"{cardUrl}/assignees/{member.User.Id}");

        var label = await ReadAsync<LabelDto>(
            await SendAsync(HttpMethod.Post, $"{board}/labels", owner, new { name = "Gấp", color = "red" }),
            HttpStatusCode.Created);
        await OkAsync(owner, HttpMethod.Put, $"{board}/labels/{label.Id}", new { name = "Rất gấp", color = "red" });
        await OkAsync(owner, HttpMethod.Put, $"{cardUrl}/labels/{label.Id}");
        await OkAsync(owner, HttpMethod.Delete, $"{cardUrl}/labels/{label.Id}");
        await OkAsync(owner, HttpMethod.Delete, $"{board}/labels/{label.Id}");

        await OkAsync(owner, HttpMethod.Delete, cardUrl);
        await OkAsync(owner, HttpMethod.Delete, $"{board}/lists/{done.Id}");
        await OkAsync(owner, HttpMethod.Delete, $"{board}/members/{member.User.Id}");

        var invite = await ReadAsync<InviteDto>(
            await SendAsync(HttpMethod.Post, $"{board}/invite", owner, new { role = "viewer" }), HttpStatusCode.Created);
        await OkAsync(guest, HttpMethod.Post, $"/invites/{invite.Token}/accept", new { });

        var items = (await GetPageAsync(owner, boardId)).Items.Reverse().ToList();

        (string Type, object Payload)[] expected =
        [
            ("boardCreated", new { name = "Board" }),
            ("boardRenamed", new { from = "Board", to = "Dự án" }),
            ("listCreated", new { list = "Cần làm" }),
            ("listCreated", new { list = "Xong" }),
            ("listRenamed", new { from = "Cần làm", to = "Sẽ làm" }),
            // Các dòng sau giữ nguyên tên lúc đó, dù card và list về sau đều bị xóa.
            ("cardCreated", new { cardId = card.Id, card = "Viết CV", list = "Sẽ làm" }),
            ("cardUpdated", new
            {
                cardId = card.Id,
                card = "Viết CV",
                newTitle = "Viết CV mới",
                descriptionChanged = false,
                dueDateChanged = true,
                dueDate = "2026-12-31"
            }),
            ("cardMoved", new { cardId = card.Id, card = "Viết CV mới", from = "Sẽ làm", to = "Xong" }),
            ("memberAdded", new { member = "Test", role = "viewer" }),
            ("memberRoleChanged", new { member = "Test", role = "editor" }),
            ("cardAssigned", new { cardId = card.Id, card = "Viết CV mới", member = "Test" }),
            ("cardUnassigned", new { cardId = card.Id, card = "Viết CV mới", member = "Test" }),
            ("labelCreated", new { label = "Gấp" }),
            ("labelUpdated", new { from = "Gấp", to = "Rất gấp" }),
            ("cardLabelAdded", new { cardId = card.Id, card = "Viết CV mới", label = "Rất gấp" }),
            ("cardLabelRemoved", new { cardId = card.Id, card = "Viết CV mới", label = "Rất gấp" }),
            ("labelDeleted", new { label = "Rất gấp" }),
            ("cardDeleted", new { cardId = card.Id, card = "Viết CV mới" }),
            ("listDeleted", new { list = "Xong" }),
            ("memberRemoved", new { member = "Test" }),
            ("memberJoined", new { })
        ];
        Assert.Equal(expected.Select(x => x.Type), items.Select(x => x.Type));
        Assert.All(expected.Zip(items), pair =>
            Assert.Equivalent(ToFields(pair.First.Payload), ToFields(pair.Second.Payload), strict: true));

        Assert.All(items.SkipLast(1), item => Assert.Equal(owner.User.Id, item.ActorId));
        Assert.Equal(guest.User.Id, items[^1].ActorId);
    }

    [Fact]
    public async Task Actions_that_change_nothing_are_not_logged()
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var board = $"/boards/{boardId}";
        var list = await CreateListAsync(owner, boardId, "List");
        var first = await CreateCardAsync(owner, boardId, list.Id, "A");
        var second = await CreateCardAsync(owner, boardId, list.Id, "B");
        await OkAsync(owner, HttpMethod.Put, $"{board}/cards/{first.Id}/assignees/{owner.User.Id}");
        var before = (await GetPageAsync(owner, boardId)).Items.Count;

        await OkAsync(owner, HttpMethod.Patch, board, new { name = "Board" });
        await OkAsync(owner, HttpMethod.Patch, $"{board}/lists/{list.Id}", new { name = "List" });
        await OkAsync(owner, HttpMethod.Put, $"{board}/cards/{first.Id}",
            new { title = "A", description = "Mô tả", version = first.Version });
        await OkAsync(owner, HttpMethod.Put, $"{board}/cards/{first.Id}/assignees/{owner.User.Id}");
        await OkAsync(owner, HttpMethod.Delete, $"{board}/cards/{second.Id}/assignees/{owner.User.Id}");
        // Đổi thứ tự trong cùng list là có thay đổi, nhưng cố ý không ghi.
        await OkAsync(owner, HttpMethod.Post, $"{board}/cards/{second.Id}/move", new { listId = list.Id });

        Assert.Equal(before, (await GetPageAsync(owner, boardId)).Items.Count);
    }

    [Fact]
    public async Task Change_is_undone_when_its_log_cannot_be_written()
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        await using var factory = _fixture.Factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(
            services => services.AddScoped<IActivityRepository, BrokenActivityRepository>()));
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", owner.AccessToken);

        var response = await client.PostAsync(
            $"/boards/{boardId}/lists", System.Net.Http.Json.JsonContent.Create(new { name = "List" }), Ct);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Empty((await GetBoardAsync(owner, boardId)).Lists);
    }

    [Fact]
    public async Task Failed_command_is_not_logged()
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var list = await CreateListAsync(owner, boardId);
        var card = await CreateCardAsync(owner, boardId, list.Id);
        var before = (await GetPageAsync(owner, boardId)).Items.Count;

        var response = await SendAsync(
            HttpMethod.Put, $"/boards/{boardId}/cards/{card.Id}", owner, new { title = "Khác", version = card.Version + 5 });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(before, (await GetPageAsync(owner, boardId)).Items.Count);
    }

    [Fact]
    public async Task Pages_do_not_overlap_even_when_new_lines_arrive()
    {
        const int size = ListActivitiesQueryHandler.PageSize;
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        for (var i = 0; i < size + 4; i++)
        {
            await CreateListAsync(owner, boardId, $"L{i}");
        }

        var first = await GetPageAsync(owner, boardId);
        await CreateListAsync(owner, boardId, "Chen vào giữa hai lần tải");
        var second = await GetPageAsync(owner, boardId, first.Items[^1].Id);

        Assert.Equal((size, true), (first.Items.Count, first.HasMore));
        // 4 list còn lại và dòng tạo board.
        Assert.Equal((5, false), (second.Items.Count, second.HasMore));
        var ids = first.Items.Concat(second.Items).Select(x => x.Id).ToList();
        Assert.Equal(ids.Distinct().OrderDescending(), ids);
    }

    [Fact]
    public async Task Viewer_can_read_but_outsider_cannot()
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var viewer = await RegisterAndLoginAsync();
        await AddMemberAsync(boardId, viewer, BoardRole.Viewer);

        Assert.Single((await GetPageAsync(viewer, boardId)).Items);
        var response = await SendAsync(
            HttpMethod.Get, $"/boards/{boardId}/activities", await RegisterAndLoginAsync());
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Deleting_a_board_deletes_its_log()
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);

        await OkAsync(owner, HttpMethod.Delete, $"/boards/{boardId}");

        Assert.False(await WithDbAsync(db => db.Activities.AnyAsync(x => x.BoardId == boardId, Ct)));
    }

    private async Task<ActivityPageDto> GetPageAsync(AuthResult user, Guid boardId, long? before = null) =>
        await ReadAsync<ActivityPageDto>(
            await SendAsync(HttpMethod.Get, $"/boards/{boardId}/activities?before={before}", user), HttpStatusCode.OK);

    private async Task OkAsync(AuthResult user, HttpMethod method, string url, object? body = null)
    {
        var response = await SendAsync(method, url, user, body);
        Assert.True(response.IsSuccessStatusCode, $"{method} {url}: {response.StatusCode}");
    }

    /// <summary>jsonb không giữ thứ tự các key, nên phải so theo từng key.</summary>
    private static Dictionary<string, string> ToFields(object payload) =>
        System.Text.Json.JsonSerializer.SerializeToElement(payload)
            .EnumerateObject()
            .ToDictionary(property => property.Name, property => property.Value.ToString());

    private sealed class BrokenActivityRepository : IActivityRepository
    {
        public Task AddAsync(Guid boardId, ActivityDetails details, CancellationToken cancellationToken) =>
            throw new InvalidOperationException("Cố ý lỗi trong test.");

        public Task<IReadOnlyList<ActivityDto>> ListAsync(
            Guid boardId, long? before, int limit, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
    }
}

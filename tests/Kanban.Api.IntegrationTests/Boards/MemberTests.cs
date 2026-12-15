using System.Net;
using Kanban.Api.IntegrationTests.Infrastructure;
using Kanban.Application.Auth;
using Kanban.Application.Members;
using Kanban.Domain.Boards;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.IntegrationTests.Boards;

public sealed class MemberTests(ApiFixture fixture) : ApiTest(fixture)
{
    [Fact]
    public async Task Owner_adds_member_who_can_then_open_the_board()
    {
        var owner = await RegisterAndLoginAsync();
        var friend = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);

        var response = await AddAsync(owner, boardId, $" {friend.User.Email.ToUpperInvariant()} ", "editor");

        var expected = new MemberDto(friend.User.Id, friend.User.Email, friend.User.DisplayName, BoardRole.Editor);
        Assert.Equal(expected, await ReadAsync<MemberDto>(response, HttpStatusCode.Created));
        Assert.Equal(BoardRole.Editor, (await GetBoardAsync(friend, boardId)).Role);

        var members = await ListAsync(friend, boardId);
        Assert.Equal([(owner.User.Id, BoardRole.Owner), (friend.User.Id, BoardRole.Editor)],
            members.Select(x => (x.UserId, x.Role)));
    }

    [Fact]
    public async Task Unknown_email_is_reported_on_the_email_field()
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);

        var response = await AddAsync(owner, boardId, NewEmail(), "viewer");

        var problem = await ReadAsync<ValidationProblemDetails>(response, HttpStatusCode.BadRequest);
        Assert.Equal(["Email"], problem.Errors.Keys);
    }

    [Fact]
    public async Task Concurrent_invites_of_same_person_add_them_once()
    {
        var owner = await RegisterAndLoginAsync();
        var friend = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);

        var responses = await Task.WhenAll(
            Enumerable.Range(0, 5).Select(_ => AddAsync(owner, boardId, friend.User.Email, "viewer")));

        Assert.Single(responses, x => x.StatusCode == HttpStatusCode.Created);
        Assert.Equal(4, responses.Count(x => x.StatusCode == HttpStatusCode.Conflict));
        Assert.Equal(2, (await ListAsync(owner, boardId)).Count);
    }

    [Fact]
    public async Task Inviting_the_owner_again_does_not_change_their_role()
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);

        var response = await AddAsync(owner, boardId, owner.User.Email, "viewer");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(BoardRole.Owner, (await GetBoardAsync(owner, boardId)).Role);
    }

    [Fact]
    public async Task Role_change_and_removal_take_effect_immediately()
    {
        var owner = await RegisterAndLoginAsync();
        var friend = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        await AddMemberAsync(boardId, friend, BoardRole.Editor);
        var url = $"/boards/{boardId}/members/{friend.User.Id}";

        var changed = await SendAsync(HttpMethod.Patch, url, owner, new { role = "viewer" });
        Assert.Equal(HttpStatusCode.NoContent, changed.StatusCode);
        // Vẫn dùng access token cũ: role đọc từ DB chứ không nằm trong token.
        var write = await SendAsync(HttpMethod.Post, $"/boards/{boardId}/lists", friend, new { name = "X" });
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await SendAsync(HttpMethod.Delete, url, owner)).StatusCode);
        var read = await SendAsync(HttpMethod.Get, $"/boards/{boardId}", friend);
        Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await SendAsync(HttpMethod.Delete, url, owner)).StatusCode);
    }

    [Fact]
    public async Task Owner_cannot_be_demoted_or_removed()
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var url = $"/boards/{boardId}/members/{owner.User.Id}";

        var demote = await SendAsync(HttpMethod.Patch, url, owner, new { role = "viewer" });
        var remove = await SendAsync(HttpMethod.Delete, url, owner);

        Assert.Equal(HttpStatusCode.Conflict, demote.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, remove.StatusCode);
        Assert.Equal(BoardRole.Owner, (await GetBoardAsync(owner, boardId)).Role);
    }

    [Theory]
    [InlineData("owner")]
    [InlineData("admin")]
    [InlineData(99)]
    [InlineData(null)]
    public async Task Only_editor_and_viewer_can_be_assigned(object? role)
    {
        var owner = await RegisterAndLoginAsync();
        var friend = await RegisterAndLoginAsync();
        var newcomer = await RegisterAsync();
        var boardId = await CreateBoardAsync(owner);
        await AddMemberAsync(boardId, friend, BoardRole.Viewer);

        var add = await SendAsync(
            HttpMethod.Post, $"/boards/{boardId}/members", owner, new { email = newcomer.Email, role });
        var change = await SendAsync(
            HttpMethod.Patch, $"/boards/{boardId}/members/{friend.User.Id}", owner, new { role });

        Assert.Equal(HttpStatusCode.BadRequest, add.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, change.StatusCode);
        Assert.Equal([BoardRole.Owner, BoardRole.Viewer], (await ListAsync(owner, boardId)).Select(x => x.Role));
    }

    [Theory]
    [InlineData(BoardRole.Editor, HttpStatusCode.OK, HttpStatusCode.Forbidden)]
    [InlineData(BoardRole.Viewer, HttpStatusCode.OK, HttpStatusCode.Forbidden)]
    [InlineData(null, HttpStatusCode.NotFound, HttpStatusCode.NotFound)]
    public async Task Only_owner_manages_members(BoardRole? role, HttpStatusCode list, HttpStatusCode manage)
    {
        var owner = await RegisterAndLoginAsync();
        var caller = await RegisterAndLoginAsync();
        var target = await RegisterAndLoginAsync();
        var newcomer = await RegisterAsync();
        var boardId = await CreateBoardAsync(owner);
        await AddMemberAsync(boardId, target, BoardRole.Viewer);
        if (role is not null)
        {
            await AddMemberAsync(boardId, caller, role.Value);
        }

        var url = $"/boards/{boardId}/members";
        Assert.Equal(list, (await SendAsync(HttpMethod.Get, url, caller)).StatusCode);
        Assert.Equal(manage, (await AddAsync(caller, boardId, newcomer.Email, "viewer")).StatusCode);
        Assert.Equal(manage, (await SendAsync(
            HttpMethod.Patch, $"{url}/{target.User.Id}", caller, new { role = "editor" })).StatusCode);
        Assert.Equal(manage, (await SendAsync(HttpMethod.Delete, $"{url}/{target.User.Id}", caller)).StatusCode);
        Assert.Contains(await ListAsync(owner, boardId),
            x => x.UserId == target.User.Id && x.Role == BoardRole.Viewer);
    }

    private Task<HttpResponseMessage> AddAsync(AuthResult caller, Guid boardId, string email, string role) =>
        SendAsync(HttpMethod.Post, $"/boards/{boardId}/members", caller, new { email, role });

    private async Task<List<MemberDto>> ListAsync(AuthResult caller, Guid boardId) =>
        await ReadAsync<List<MemberDto>>(
            await SendAsync(HttpMethod.Get, $"/boards/{boardId}/members", caller), HttpStatusCode.OK);
}

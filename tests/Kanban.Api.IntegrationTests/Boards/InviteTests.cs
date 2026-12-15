using System.Net;
using Kanban.Api.IntegrationTests.Infrastructure;
using Kanban.Application.Auth;
using Kanban.Application.Invites;
using Kanban.Application.Invites.AcceptInvite;
using Kanban.Domain.Boards;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Api.IntegrationTests.Boards;

public sealed class InviteTests(ApiFixture fixture) : ApiTest(fixture)
{
    [Theory]
    [InlineData("editor", BoardRole.Editor)]
    [InlineData("viewer", BoardRole.Viewer)]
    public async Task Outsider_previews_then_joins_with_the_role_of_the_link(string role, BoardRole expected)
    {
        var owner = await RegisterAndLoginAsync();
        var friend = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var invite = await CreateAsync(owner, boardId, role);

        var preview = await PreviewAsync(friend, invite.Token);
        Assert.Equal(new InvitePreviewDto("Board", owner.User.DisplayName, expected, null), preview);
        // Xem trước chưa làm ai thành thành viên.
        Assert.Equal(HttpStatusCode.NotFound, (await SendAsync(HttpMethod.Get, $"/boards/{boardId}", friend)).StatusCode);

        var joined = await ReadAsync<AcceptInviteResult>(await AcceptAsync(friend, invite.Token), HttpStatusCode.OK);

        Assert.Equal(boardId, joined.BoardId);
        Assert.Equal(expected, (await GetBoardAsync(friend, boardId)).Role);
        Assert.Equal(boardId, (await PreviewAsync(friend, invite.Token)).JoinedBoardId);
    }

    [Fact]
    public async Task Link_works_for_many_people_and_joining_twice_is_harmless()
    {
        var owner = await RegisterAndLoginAsync();
        var first = await RegisterAndLoginAsync();
        var second = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var invite = await CreateAsync(owner, boardId, "viewer");

        var responses = await Task.WhenAll(
            Enumerable.Range(0, 5).Select(_ => AcceptAsync(first, invite.Token)).Append(AcceptAsync(second, invite.Token)));

        Assert.All(responses, x => Assert.Equal(HttpStatusCode.OK, x.StatusCode));
        Assert.Equal(3, await WithDbAsync(db => db.BoardMembers.CountAsync(x => x.BoardId == boardId, Ct)));
    }

    [Fact]
    public async Task Existing_members_keep_their_role()
    {
        var owner = await RegisterAndLoginAsync();
        var editor = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        await AddMemberAsync(boardId, editor, BoardRole.Editor);
        var invite = await CreateAsync(owner, boardId, "viewer");

        Assert.Equal(HttpStatusCode.OK, (await AcceptAsync(owner, invite.Token)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await AcceptAsync(editor, invite.Token)).StatusCode);

        Assert.Equal(BoardRole.Owner, (await GetBoardAsync(owner, boardId)).Role);
        Assert.Equal(BoardRole.Editor, (await GetBoardAsync(editor, boardId)).Role);
    }

    [Fact]
    public async Task Creating_a_new_link_disables_the_old_one()
    {
        var owner = await RegisterAndLoginAsync();
        var friend = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var old = await CreateAsync(owner, boardId, "editor");
        var current = await CreateAsync(owner, boardId, "viewer");

        Assert.Equal(HttpStatusCode.NotFound, (await AcceptAsync(friend, old.Token)).StatusCode);
        Assert.Equal(current.Token, (await ReadAsync<InviteDto>(await GetAsync(owner, boardId), HttpStatusCode.OK)).Token);
        Assert.Equal(HttpStatusCode.OK, (await AcceptAsync(friend, current.Token)).StatusCode);
        Assert.Equal(BoardRole.Viewer, (await GetBoardAsync(friend, boardId)).Role);
    }

    [Fact]
    public async Task Concurrent_creations_leave_one_working_link()
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);

        var created = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => CreateAsync(owner, boardId, "viewer")));

        var current = await ReadAsync<InviteDto>(await GetAsync(owner, boardId), HttpStatusCode.OK);
        Assert.Contains(current.Token, created.Select(x => x.Token));
        Assert.Equal(5, created.Select(x => x.Token).Distinct().Count());
    }

    [Fact]
    public async Task Turned_off_link_stops_working_but_keeps_people_who_joined()
    {
        var owner = await RegisterAndLoginAsync();
        var early = await RegisterAndLoginAsync();
        var late = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var invite = await CreateAsync(owner, boardId, "editor");
        await AcceptAsync(early, invite.Token);

        var off = await SendAsync(HttpMethod.Delete, $"/boards/{boardId}/invite", owner);

        Assert.Equal(HttpStatusCode.NoContent, off.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await GetAsync(owner, boardId)).StatusCode);
        await AssertUnusableAsync(late, invite.Token);
        Assert.Equal(BoardRole.Editor, (await GetBoardAsync(early, boardId)).Role);
    }

    [Fact]
    public async Task Expired_link_is_as_good_as_none()
    {
        var owner = await RegisterAndLoginAsync();
        var friend = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var invite = await CreateAsync(owner, boardId, "editor");
        Assert.InRange(invite.ExpiresAt, DateTimeOffset.UtcNow.AddDays(6.9), DateTimeOffset.UtcNow.AddDays(7.1));

        await WithDbAsync(db => db.BoardInvites.Where(x => x.BoardId == boardId)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.ExpiresAt, DateTimeOffset.UtcNow.AddSeconds(-1)), Ct));

        await AssertUnusableAsync(friend, invite.Token);
        Assert.Equal(HttpStatusCode.NoContent, (await GetAsync(owner, boardId)).StatusCode);
    }

    [Theory]
    [InlineData(BoardRole.Editor, HttpStatusCode.Forbidden)]
    [InlineData(BoardRole.Viewer, HttpStatusCode.Forbidden)]
    [InlineData(null, HttpStatusCode.NotFound)]
    public async Task Only_owner_manages_the_link(BoardRole? role, HttpStatusCode expected)
    {
        var owner = await RegisterAndLoginAsync();
        var caller = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var invite = await CreateAsync(owner, boardId, "viewer");
        if (role is not null)
        {
            await AddMemberAsync(boardId, caller, role.Value);
        }

        var url = $"/boards/{boardId}/invite";
        Assert.Equal(expected, (await SendAsync(HttpMethod.Get, url, caller)).StatusCode);
        Assert.Equal(expected, (await SendAsync(HttpMethod.Post, url, caller, new { role = "editor" })).StatusCode);
        Assert.Equal(expected, (await SendAsync(HttpMethod.Delete, url, caller)).StatusCode);
        Assert.Equal(invite.Token, (await ReadAsync<InviteDto>(await GetAsync(owner, boardId), HttpStatusCode.OK)).Token);
    }

    [Theory]
    [InlineData("owner")]
    [InlineData("admin")]
    [InlineData(null)]
    public async Task Link_cannot_grant_other_roles(string? role)
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);

        var response = await SendAsync(HttpMethod.Post, $"/boards/{boardId}/invite", owner, new { role });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Anonymous_and_wrong_tokens_are_rejected()
    {
        var owner = await RegisterAndLoginAsync();
        var invite = await CreateAsync(owner, await CreateBoardAsync(owner), "viewer");

        Assert.Equal(HttpStatusCode.Unauthorized,
            (await SendAsync(HttpMethod.Get, $"/invites/{invite.Token}", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await SendAsync(HttpMethod.Post, $"/invites/{invite.Token}/accept", null)).StatusCode);
        await AssertUnusableAsync(owner, "khong-co-that");
    }

    private async Task AssertUnusableAsync(AuthResult user, string token)
    {
        Assert.Equal(HttpStatusCode.NotFound, (await SendAsync(HttpMethod.Get, $"/invites/{token}", user)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await AcceptAsync(user, token)).StatusCode);
    }

    private async Task<InviteDto> CreateAsync(AuthResult owner, Guid boardId, string role) =>
        await ReadAsync<InviteDto>(
            await SendAsync(HttpMethod.Post, $"/boards/{boardId}/invite", owner, new { role }), HttpStatusCode.Created);

    private Task<HttpResponseMessage> GetAsync(AuthResult user, Guid boardId) =>
        SendAsync(HttpMethod.Get, $"/boards/{boardId}/invite", user);

    private async Task<InvitePreviewDto> PreviewAsync(AuthResult user, string token) =>
        await ReadAsync<InvitePreviewDto>(
            await SendAsync(HttpMethod.Get, $"/invites/{token}", user), HttpStatusCode.OK);

    private Task<HttpResponseMessage> AcceptAsync(AuthResult user, string token) =>
        SendAsync(HttpMethod.Post, $"/invites/{token}/accept", user);
}

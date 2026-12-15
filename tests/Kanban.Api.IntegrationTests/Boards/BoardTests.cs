using System.Net;
using Kanban.Api.IntegrationTests.Infrastructure;
using Kanban.Application.Auth;
using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Api.IntegrationTests.Boards;

public sealed class BoardTests(ApiFixture fixture) : ApiTest(fixture)
{
    [Fact]
    public async Task Creator_becomes_owner_and_can_open_the_board()
    {
        var owner = await RegisterAndLoginAsync();

        var response = await SendAsync(HttpMethod.Post, "/boards", owner, new { name = "  Dự án  " });

        var created = await ReadAsync<BoardDto>(response, HttpStatusCode.Created);
        Assert.Equal("Dự án", created.Name);
        Assert.Equal(BoardRole.Owner, created.Role);
        Assert.Equal($"/boards/{created.Id}", response.Headers.Location?.AbsolutePath);

        var opened = await GetBoardAsync(owner, created.Id);
        Assert.Equal((created.Id, created.Name, created.Role), (opened.Id, opened.Name, opened.Role));
    }

    [Fact]
    public async Task Role_is_sent_as_text()
    {
        var owner = await RegisterAndLoginAsync();

        var response = await SendAsync(HttpMethod.Post, "/boards", owner, new { name = "Board" });

        Assert.Contains("\"role\":\"owner\"", await response.Content.ReadAsStringAsync(Ct));
    }

    [Fact]
    public async Task List_contains_only_my_boards_newest_first()
    {
        var me = await RegisterAndLoginAsync();
        var other = await RegisterAndLoginAsync();
        var first = await CreateBoardAsync(me);
        var second = await CreateBoardAsync(me);
        var shared = await CreateBoardAsync(other);
        await CreateBoardAsync(other);
        await AddMemberAsync(shared, me, BoardRole.Viewer);

        var boards = await ReadAsync<List<BoardDto>>(
            await SendAsync(HttpMethod.Get, "/boards", me), HttpStatusCode.OK);

        Assert.Equal(
            [(shared, BoardRole.Viewer), (second, BoardRole.Owner), (first, BoardRole.Owner)],
            boards.Select(x => (x.Id, x.Role)));
    }

    [Theory]
    [InlineData("GET", null)]
    [InlineData("PATCH", "Chiếm")]
    // Tên sai vẫn phải nhận 404: kiểm tra quyền chạy trước validation.
    [InlineData("PATCH", "   ")]
    [InlineData("DELETE", null)]
    public async Task Outsider_cannot_tell_a_real_board_from_a_missing_one(string method, string? name)
    {
        var owner = await RegisterAndLoginAsync();
        var outsider = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var body = name is null ? null : new { name };

        var real = await SendAsync(new HttpMethod(method), $"/boards/{boardId}", outsider, body);
        var missing = await SendAsync(new HttpMethod(method), $"/boards/{Guid.NewGuid()}", outsider, body);

        var realProblem = await ReadAsync<ProblemDetails>(real, HttpStatusCode.NotFound);
        var missingProblem = await ReadAsync<ProblemDetails>(missing, HttpStatusCode.NotFound);
        Assert.Equal(missingProblem.Detail, realProblem.Detail);
        Assert.Equal("Board", (await GetBoardAsync(owner, boardId)).Name);
    }

    [Theory]
    [InlineData(BoardRole.Viewer, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden)]
    [InlineData(BoardRole.Editor, HttpStatusCode.NoContent, HttpStatusCode.Forbidden)]
    [InlineData(BoardRole.Owner, HttpStatusCode.NoContent, HttpStatusCode.NoContent)]
    public async Task Role_decides_who_can_rename_and_delete(
        BoardRole role, HttpStatusCode rename, HttpStatusCode delete)
    {
        var owner = await RegisterAndLoginAsync();
        var member = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        await AddMemberAsync(boardId, member, role);

        Assert.Equal(role, (await GetBoardAsync(member, boardId)).Role);

        var renamed = await SendAsync(HttpMethod.Patch, $"/boards/{boardId}", member, new { name = " Tên mới " });
        Assert.Equal(rename, renamed.StatusCode);
        Assert.Equal(
            rename == HttpStatusCode.NoContent ? "Tên mới" : "Board",
            (await GetBoardAsync(owner, boardId)).Name);

        var deleted = await SendAsync(HttpMethod.Delete, $"/boards/{boardId}", member);
        Assert.Equal(delete, deleted.StatusCode);
        Assert.Equal(
            delete == HttpStatusCode.NoContent ? HttpStatusCode.NotFound : HttpStatusCode.OK,
            (await SendAsync(HttpMethod.Get, $"/boards/{boardId}", owner)).StatusCode);
    }

    [Fact]
    public async Task Delete_also_removes_members()
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);

        await SendAsync(HttpMethod.Delete, $"/boards/{boardId}", owner);

        Assert.False(await WithDbAsync(db => db.BoardMembers.AnyAsync(x => x.BoardId == boardId, Ct)));
    }

    [Theory]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task Rejects_blank_name(string? name)
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);

        var create = await SendAsync(HttpMethod.Post, "/boards", owner, new { name });
        var rename = await SendAsync(HttpMethod.Patch, $"/boards/{boardId}", owner, new { name });

        await ReadAsync<ValidationProblemDetails>(create, HttpStatusCode.BadRequest);
        await ReadAsync<ValidationProblemDetails>(rename, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Requires_login() =>
        Assert.Equal(HttpStatusCode.Unauthorized, (await SendAsync(HttpMethod.Get, "/boards", null)).StatusCode);

    private async Task<Guid> CreateBoardAsync(AuthResult owner)
    {
        var response = await SendAsync(HttpMethod.Post, "/boards", owner, new { name = "Board" });
        return (await ReadAsync<BoardDto>(response, HttpStatusCode.Created)).Id;
    }

    private async Task<BoardDto> GetBoardAsync(AuthResult user, Guid boardId) =>
        await ReadAsync<BoardDto>(await SendAsync(HttpMethod.Get, $"/boards/{boardId}", user), HttpStatusCode.OK);

    // Chưa có API mời thành viên nên thêm thẳng vào DB.
    private Task<int> AddMemberAsync(Guid boardId, AuthResult user, BoardRole role) => WithDbAsync(db =>
    {
        db.BoardMembers.Add(new BoardMember(boardId, user.User.Id, role, DateTimeOffset.UtcNow));
        return db.SaveChangesAsync(Ct);
    });
}

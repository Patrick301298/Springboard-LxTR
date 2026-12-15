using System.Net;
using Kanban.Api.IntegrationTests.Infrastructure;
using Kanban.Application.Auth;
using Kanban.Application.Cards;
using Kanban.Application.Labels;
using Kanban.Domain.Boards;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.IntegrationTests.Boards;

public sealed class AssigneeAndLabelTests(ApiFixture fixture) : ApiTest(fixture)
{
    [Fact]
    public async Task Assigning_and_unassigning_can_be_repeated()
    {
        var (owner, boardId, card) = await ArrangeAsync();
        var friend = await RegisterAndLoginAsync();
        await AddMemberAsync(boardId, friend, BoardRole.Viewer);
        var url = $"/boards/{boardId}/cards/{card.Id}/assignees/{friend.User.Id}";

        await ExpectAsync(HttpStatusCode.NoContent, HttpMethod.Put, url, owner);
        await ExpectAsync(HttpStatusCode.NoContent, HttpMethod.Put, url, owner);
        Assert.Equal(
            [new AssigneeDto(friend.User.Id, friend.User.DisplayName)], (await GetCardAsync(owner, boardId)).Assignees);

        await ExpectAsync(HttpStatusCode.NoContent, HttpMethod.Delete, url, owner);
        await ExpectAsync(HttpStatusCode.NoContent, HttpMethod.Delete, url, owner);
        Assert.Empty((await GetCardAsync(owner, boardId)).Assignees);
    }

    [Fact]
    public async Task Only_members_can_be_assigned()
    {
        var (owner, boardId, card) = await ArrangeAsync();
        var outsider = await RegisterAndLoginAsync();

        await ExpectAsync(HttpStatusCode.NotFound, HttpMethod.Put,
            $"/boards/{boardId}/cards/{card.Id}/assignees/{outsider.User.Id}", owner);

        Assert.Empty((await GetCardAsync(owner, boardId)).Assignees);
    }

    /// <summary>Gỡ khỏi board này không được ảnh hưởng card ở board khác của cùng người đó.</summary>
    [Fact]
    public async Task Removing_a_member_unassigns_them_on_that_board_only()
    {
        var (owner, boardId, card) = await ArrangeAsync();
        var (_, otherBoardId, otherCard) = await ArrangeAsync(owner);
        var friend = await RegisterAndLoginAsync();
        foreach (var (board, target) in new[] { (boardId, card), (otherBoardId, otherCard) })
        {
            await AddMemberAsync(board, friend, BoardRole.Editor);
            await ExpectAsync(HttpStatusCode.NoContent, HttpMethod.Put,
                $"/boards/{board}/cards/{target.Id}/assignees/{friend.User.Id}", owner);
        }

        await ExpectAsync(
            HttpStatusCode.NoContent, HttpMethod.Delete, $"/boards/{boardId}/members/{friend.User.Id}", owner);

        Assert.Empty((await GetCardAsync(owner, boardId)).Assignees);
        Assert.Single((await GetCardAsync(owner, otherBoardId)).Assignees);
    }

    [Fact]
    public async Task Label_lifecycle()
    {
        var (owner, boardId, card) = await ArrangeAsync();
        var label = await CreateLabelAsync(owner, boardId, " Gấp ", "red");
        var labelUrl = $"/boards/{boardId}/labels/{label.Id}";
        var cardLabelUrl = $"/boards/{boardId}/cards/{card.Id}/labels/{label.Id}";
        Assert.Equal("Gấp", label.Name);

        await ExpectAsync(HttpStatusCode.NoContent, HttpMethod.Put, cardLabelUrl, owner);
        await ExpectAsync(HttpStatusCode.NoContent, HttpMethod.Put, cardLabelUrl, owner);
        await ExpectAsync(
            HttpStatusCode.NoContent, HttpMethod.Put, labelUrl, owner, new { name = "Từ từ", color = "green" });
        Assert.Equal(
            [new LabelDto(label.Id, "Từ từ", LabelColor.Green)], (await GetBoardAsync(owner, boardId)).Labels);
        Assert.Equal([label.Id], (await GetCardAsync(owner, boardId)).LabelIds);

        await ExpectAsync(HttpStatusCode.NoContent, HttpMethod.Delete, cardLabelUrl, owner);
        Assert.Empty((await GetCardAsync(owner, boardId)).LabelIds);

        await ExpectAsync(HttpStatusCode.NoContent, HttpMethod.Put, cardLabelUrl, owner);
        await ExpectAsync(HttpStatusCode.NoContent, HttpMethod.Delete, labelUrl, owner);
        Assert.Empty((await GetBoardAsync(owner, boardId)).Labels);
        Assert.Empty((await GetCardAsync(owner, boardId)).LabelIds);
        await ExpectAsync(HttpStatusCode.NotFound, HttpMethod.Delete, labelUrl, owner);
    }

    /// <summary>Cùng một owner: có quyền ở cả hai board vẫn không được dùng label của board này cho board kia.</summary>
    [Fact]
    public async Task Labels_stay_inside_their_board()
    {
        var (owner, boardId, card) = await ArrangeAsync();
        var (_, otherBoardId, _) = await ArrangeAsync(owner);
        var label = await CreateLabelAsync(owner, otherBoardId);
        var url = $"/boards/{boardId}/labels/{label.Id}";

        await ExpectAsync(HttpStatusCode.NotFound, HttpMethod.Put,
            $"/boards/{boardId}/cards/{card.Id}/labels/{label.Id}", owner);
        await ExpectAsync(HttpStatusCode.NotFound, HttpMethod.Put, url, owner, new { name = "X", color = "red" });
        await ExpectAsync(HttpStatusCode.NotFound, HttpMethod.Delete, url, owner);

        Assert.Empty((await GetCardAsync(owner, boardId)).LabelIds);
        Assert.Equal([label], (await GetBoardAsync(owner, otherBoardId)).Labels);
    }

    [Fact]
    public async Task Viewer_cannot_change_labels()
    {
        var (owner, boardId, _) = await ArrangeAsync();
        var label = await CreateLabelAsync(owner, boardId);
        var viewer = await RegisterAndLoginAsync();
        await AddMemberAsync(boardId, viewer, BoardRole.Viewer);
        var url = $"/boards/{boardId}/labels";
        var body = new { name = "X", color = "red" };

        await ExpectAsync(HttpStatusCode.Forbidden, HttpMethod.Post, url, viewer, body);
        await ExpectAsync(HttpStatusCode.Forbidden, HttpMethod.Put, $"{url}/{label.Id}", viewer, body);
        await ExpectAsync(HttpStatusCode.Forbidden, HttpMethod.Delete, $"{url}/{label.Id}", viewer);

        Assert.Equal([label], (await GetBoardAsync(viewer, boardId)).Labels);
    }

    [Fact]
    public async Task Rejects_invalid_labels()
    {
        var (owner, boardId, _) = await ArrangeAsync();

        foreach (var body in new object[]
        {
            new { name = " ", color = "red" },
            new { name = new string('x', Label.NameMaxLength + 1), color = "red" },
            new { name = "Thiếu màu" },
            new { name = "Màu lạ", color = "chartreuse" },
            new { name = "Màu số", color = 99 }
        })
        {
            var response = await SendAsync(HttpMethod.Post, $"/boards/{boardId}/labels", owner, body);
            await ReadAsync<ValidationProblemDetails>(response, HttpStatusCode.BadRequest);
        }
    }

    /// <summary>Nhiều assignee và nhiều label cùng lúc không được làm card hay phần tử nào bị lặp.</summary>
    [Fact]
    public async Task Concurrent_changes_to_one_card_are_all_kept()
    {
        var (owner, boardId, card) = await ArrangeAsync();
        var friends = new List<AuthResult> { owner };
        for (var i = 0; i < 2; i++)
        {
            friends.Add(await RegisterAndLoginAsync());
            await AddMemberAsync(boardId, friends[^1], BoardRole.Editor);
        }

        var labels = await Task.WhenAll(Enumerable.Range(0, 3).Select(_ => CreateLabelAsync(owner, boardId)));
        var url = $"/boards/{boardId}/cards/{card.Id}";

        await Task.WhenAll(
            friends.Select(x => ExpectAsync(
                HttpStatusCode.NoContent, HttpMethod.Put, $"{url}/assignees/{x.User.Id}", x))
            .Concat(labels.Select(x => ExpectAsync(
                HttpStatusCode.NoContent, HttpMethod.Put, $"{url}/labels/{x.Id}", owner))));

        var saved = await GetCardAsync(owner, boardId);
        Assert.Equal(friends.Select(x => x.User.Id).Order(), saved.Assignees.Select(x => x.UserId).Order());
        Assert.Equal(labels.Select(x => x.Id).Order(), saved.LabelIds.Order());
    }

    [Fact]
    public async Task Moving_a_card_keeps_its_details()
    {
        var (owner, boardId, card) = await ArrangeAsync();
        var label = await CreateLabelAsync(owner, boardId);
        var url = $"/boards/{boardId}/cards/{card.Id}";
        await ExpectAsync(HttpStatusCode.NoContent, HttpMethod.Put, $"{url}/labels/{label.Id}", owner);
        await ExpectAsync(HttpStatusCode.NoContent, HttpMethod.Put, $"{url}/assignees/{owner.User.Id}", owner);
        await ExpectAsync(
            HttpStatusCode.NoContent, HttpMethod.Put, url, owner, new { title = "Card", dueDate = "2026-12-31", version = 1 });
        var target = await CreateListAsync(owner, boardId);

        var response = await SendAsync(HttpMethod.Post, $"{url}/move", owner, new { listId = target.Id });

        var moved = await ReadAsync<CardDto>(response, HttpStatusCode.OK);
        Assert.Equal([moved], (await GetBoardAsync(owner, boardId)).Lists[1].Cards, SameCard);
        Assert.Equal(new DateOnly(2026, 12, 31), moved.DueDate);
        Assert.Equal([label.Id], moved.LabelIds);
        Assert.Equal([owner.User.Id], moved.Assignees.Select(x => x.UserId));
    }

    /// <summary>Một board có một list và một card.</summary>
    private async Task<(AuthResult Owner, Guid BoardId, CardDto Card)> ArrangeAsync(AuthResult? owner = null)
    {
        owner ??= await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var list = await CreateListAsync(owner, boardId);
        return (owner, boardId, await CreateCardAsync(owner, boardId, list.Id));
    }

    private async Task<CardDto> GetCardAsync(AuthResult user, Guid boardId) =>
        Assert.Single((await GetBoardAsync(user, boardId)).Lists[0].Cards);

    private async Task<LabelDto> CreateLabelAsync(
        AuthResult user, Guid boardId, string name = "Label", string color = "blue")
    {
        var response = await SendAsync(HttpMethod.Post, $"/boards/{boardId}/labels", user, new { name, color });
        return await ReadAsync<LabelDto>(response, HttpStatusCode.Created);
    }

    private async Task ExpectAsync(
        HttpStatusCode expected, HttpMethod method, string url, AuthResult user, object? body = null) =>
        Assert.Equal(expected, (await SendAsync(method, url, user, body)).StatusCode);
}

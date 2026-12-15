using System.Net;
using Kanban.Api.IntegrationTests.Infrastructure;
using Kanban.Application.Auth;
using Kanban.Application.Cards;
using Kanban.Domain.Boards;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Api.IntegrationTests.Boards;

public sealed class ListAndCardTests(ApiFixture fixture) : ApiTest(fixture)
{
    [Fact]
    public async Task Board_returns_lists_and_cards_in_order()
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var todo = await CreateListAsync(owner, boardId, " Cần làm ");
        await CreateListAsync(owner, boardId, "Đang làm");
        var first = await CreateCardAsync(owner, boardId, todo.Id, " Một ");
        var second = await CreateCardAsync(owner, boardId, todo.Id, "Hai");

        var board = await GetBoardAsync(owner, boardId);

        Assert.Equal(["Cần làm", "Đang làm"], board.Lists.Select(x => x.Name));
        Assert.Equal([first, second], board.Lists[0].Cards, SameCard);
        Assert.Equal("Một", first.Title);
        Assert.Empty(board.Lists[1].Cards);
    }

    [Fact]
    public async Task Order_follows_position_not_creation_time()
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var list = await CreateListAsync(owner, boardId);
        var first = await CreateCardAsync(owner, boardId, list.Id);
        var second = await CreateCardAsync(owner, boardId, list.Id);
        await WithDbAsync(db => db.Cards
            .Where(x => x.Id == second.Id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Position, "000000i"), Ct));

        var board = await GetBoardAsync(owner, boardId);

        Assert.Equal([second.Id, first.Id], board.Lists[0].Cards.Select(x => x.Id));
    }

    // Kiểm tra schema thay vì thử sắp xếp: image alpine sắp gần giống "C" ở mọi locale,
    // nên test hành vi vẫn xanh dù thiếu collation.
    [Theory]
    [InlineData("lists")]
    [InlineData("cards")]
    public async Task Position_column_uses_byte_order_collation(string table)
    {
        var collations = await WithDbAsync(db => db.Database.SqlQuery<string>(
            $"""
            SELECT collation_name::text AS "Value" FROM information_schema.columns
            WHERE table_name = {table} AND column_name = 'position'
            """).ToListAsync(Ct));

        Assert.Equal(["C"], collations);
    }

    [Fact]
    public async Task Concurrent_appends_get_distinct_positions()
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);

        var lists = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => CreateListAsync(owner, boardId)));
        var cards = await Task.WhenAll(
            Enumerable.Range(0, 10).Select(_ => CreateCardAsync(owner, boardId, lists[0].Id)));

        Assert.Equal(10, lists.Select(x => x.Position).Distinct().Count());
        Assert.Equal(10, cards.Select(x => x.Position).Distinct().Count());
    }

    [Fact]
    public async Task Update_replaces_the_whole_content()
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var list = await CreateListAsync(owner, boardId);
        var card = await CreateCardAsync(owner, boardId, list.Id);

        var url = $"/boards/{boardId}/cards/{card.Id}";

        var response = await SendAsync(
            HttpMethod.Put, url, owner, new { title = " Mới ", description = "  ", dueDate = "2026-02-28", version = 1 });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var saved = Assert.Single((await GetBoardAsync(owner, boardId)).Lists[0].Cards);
        var expected = card with { Title = "Mới", Description = null, DueDate = new DateOnly(2026, 2, 28), Version = 2 };
        Assert.Equal(expected, saved, SameCard);

        // Không gửi dueDate nghĩa là xóa hạn.
        await SendAsync(HttpMethod.Put, url, owner, new { title = "Mới", version = 2 });
        saved = Assert.Single((await GetBoardAsync(owner, boardId)).Lists[0].Cards);
        Assert.Null(saved.DueDate);
    }

    [Fact]
    public async Task Rename_and_delete_list_with_its_cards()
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var list = await CreateListAsync(owner, boardId);
        var card = await CreateCardAsync(owner, boardId, list.Id);
        var url = $"/boards/{boardId}/lists/{list.Id}";

        var renamed = await SendAsync(HttpMethod.Patch, url, owner, new { name = " Xong " });
        Assert.Equal(HttpStatusCode.NoContent, renamed.StatusCode);
        Assert.Equal("Xong", Assert.Single((await GetBoardAsync(owner, boardId)).Lists).Name);

        Assert.Equal(HttpStatusCode.NoContent, (await SendAsync(HttpMethod.Delete, url, owner)).StatusCode);
        Assert.Empty((await GetBoardAsync(owner, boardId)).Lists);
        Assert.False(await WithDbAsync(db => db.Cards.AnyAsync(x => x.Id == card.Id, Ct)));
    }

    [Fact]
    public async Task Delete_card_leaves_the_others()
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var list = await CreateListAsync(owner, boardId);
        var card = await CreateCardAsync(owner, boardId, list.Id);
        var other = await CreateCardAsync(owner, boardId, list.Id);
        var url = $"/boards/{boardId}/cards/{card.Id}";

        Assert.Equal(HttpStatusCode.NoContent, (await SendAsync(HttpMethod.Delete, url, owner)).StatusCode);

        Assert.Equal([other], (await GetBoardAsync(owner, boardId)).Lists[0].Cards, SameCard);
        Assert.Equal(HttpStatusCode.NotFound, (await SendAsync(HttpMethod.Delete, url, owner)).StatusCode);
    }

    [Theory]
    [InlineData(BoardRole.Viewer, HttpStatusCode.Forbidden)]
    [InlineData(null, HttpStatusCode.NotFound)]
    public async Task Viewer_and_outsider_cannot_change_anything(BoardRole? role, HttpStatusCode expected)
    {
        var owner = await RegisterAndLoginAsync();
        var caller = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var list = await CreateListAsync(owner, boardId);
        var card = await CreateCardAsync(owner, boardId, list.Id);
        if (role is not null)
        {
            await AddMemberAsync(boardId, caller, role.Value);
        }

        Assert.All(await TryEveryWriteAsync(caller, boardId, list.Id, card), x => Assert.Equal(expected, x));
        await AssertUntouchedAsync(owner, boardId, card);
    }

    [Fact]
    public async Task Editor_can_create_lists_and_cards()
    {
        var owner = await RegisterAndLoginAsync();
        var editor = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        await AddMemberAsync(boardId, editor, BoardRole.Editor);

        var list = await CreateListAsync(editor, boardId);
        var card = await CreateCardAsync(editor, boardId, list.Id);

        Assert.Equal([card], (await GetBoardAsync(owner, boardId)).Lists[0].Cards, SameCard);
    }

    /// <summary>Có quyền owner ở board mình, rồi nhét id list/card của board người khác vào URL.</summary>
    [Fact]
    public async Task Cannot_reach_another_board_through_my_own()
    {
        var victim = await RegisterAndLoginAsync();
        var victimBoard = await CreateBoardAsync(victim);
        var list = await CreateListAsync(victim, victimBoard);
        var card = await CreateCardAsync(victim, victimBoard, list.Id);
        var attacker = await RegisterAndLoginAsync();
        var attackerBoard = await CreateBoardAsync(attacker);

        var results = await TryEveryWriteAsync(attacker, attackerBoard, list.Id, card, includeCreateList: false);

        Assert.All(results, x => Assert.Equal(HttpStatusCode.NotFound, x));
        await AssertUntouchedAsync(victim, victimBoard, card);
    }

    [Fact]
    public async Task Rejects_invalid_input()
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var list = await CreateListAsync(owner, boardId);
        var card = await CreateCardAsync(owner, boardId, list.Id);
        var lists = $"/boards/{boardId}/lists";
        var tooLong = new string('x', Card.DescriptionMaxLength + 1);

        HttpResponseMessage[] responses =
        [
            await SendAsync(HttpMethod.Post, lists, owner, new { name = " " }),
            await SendAsync(HttpMethod.Patch, $"{lists}/{list.Id}", owner, new { name = " " }),
            await SendAsync(HttpMethod.Post, $"{lists}/{list.Id}/cards", owner, new { title = " " }),
            await SendAsync(HttpMethod.Put, $"/boards/{boardId}/cards/{card.Id}", owner,
                new { title = "Hợp lệ", description = tooLong, version = 1 }),
            await SendAsync(HttpMethod.Put, $"/boards/{boardId}/cards/{card.Id}", owner,
                new { title = "Hợp lệ", dueDate = "2026-02-30", version = 1 }),
            await SendAsync(HttpMethod.Put, $"/boards/{boardId}/cards/{card.Id}", owner, new { title = "Thiếu version" })
        ];

        foreach (var response in responses)
        {
            await ReadAsync<ValidationProblemDetails>(response, HttpStatusCode.BadRequest);
        }
    }

    private async Task<List<HttpStatusCode>> TryEveryWriteAsync(
        AuthResult caller, Guid boardId, Guid listId, CardDto card, bool includeCreateList = true)
    {
        var lists = $"/boards/{boardId}/lists";
        var cardUrl = $"/boards/{boardId}/cards/{card.Id}";
        List<HttpStatusCode> results = [];

        if (includeCreateList)
        {
            results.Add((await SendAsync(HttpMethod.Post, lists, caller, new { name = "X" })).StatusCode);
        }

        results.Add((await SendAsync(HttpMethod.Patch, $"{lists}/{listId}", caller, new { name = "X" })).StatusCode);
        results.Add((await SendAsync(
            HttpMethod.Post, $"{lists}/{listId}/cards", caller, new { title = "X" })).StatusCode);
        results.Add((await SendAsync(HttpMethod.Put, cardUrl, caller, new { title = "X", version = 1 })).StatusCode);
        results.Add((await SendAsync(HttpMethod.Post, $"{cardUrl}/move", caller, new { listId })).StatusCode);
        foreach (var link in new[] { $"assignees/{caller.User.Id}", $"labels/{Guid.NewGuid()}" })
        {
            results.Add((await SendAsync(HttpMethod.Put, $"{cardUrl}/{link}", caller)).StatusCode);
            results.Add((await SendAsync(HttpMethod.Delete, $"{cardUrl}/{link}", caller)).StatusCode);
        }

        results.Add((await SendAsync(HttpMethod.Delete, cardUrl, caller)).StatusCode);
        results.Add((await SendAsync(HttpMethod.Delete, $"{lists}/{listId}", caller)).StatusCode);
        return results;
    }

    private async Task AssertUntouchedAsync(AuthResult owner, Guid boardId, CardDto card)
    {
        var list = Assert.Single((await GetBoardAsync(owner, boardId)).Lists);
        Assert.Equal("List", list.Name);
        Assert.Equal([card], list.Cards, SameCard);
    }
}

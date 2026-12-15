using System.Net;
using Kanban.Api.IntegrationTests.Infrastructure;
using Kanban.Application.Auth;
using Kanban.Application.Cards;
using Kanban.Domain.Ordering;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Api.IntegrationTests.Boards;

public sealed class MoveCardTests(ApiFixture fixture) : ApiTest(fixture)
{
    // List ban đầu: A B C D. Số là chỉ số của card, previous = null là lên đầu.
    [Theory]
    [InlineData(2, null, "CABD")]
    [InlineData(0, 1, "BACD")]
    [InlineData(0, 3, "BCDA")]
    [InlineData(3, 0, "ADBC")]
    [InlineData(1, 0, "ABCD")]
    [InlineData(0, null, "ABCD")]
    public async Task Moves_within_a_list(int card, int? previous, string expected)
    {
        var (owner, boardId, listId, cards) = await ArrangeAsync("ABCD");

        var moved = await MoveAsync(owner, boardId, cards[card], listId, previous is null ? null : cards[previous.Value]);

        var list = (await GetBoardAsync(owner, boardId)).Lists[0];
        Assert.Equal(expected, Titles(list.Cards));
        // Response phải khớp với DB, vì client sẽ dùng position này.
        Assert.Contains(moved, list.Cards, SameCard);
        // Chỉ card được kéo đổi khóa.
        Assert.Equal(
            cards.Where(x => x.Id != moved.Id),
            list.Cards.Where(x => x.Id != moved.Id).OrderBy(x => x.Title),
            SameCard);
    }

    [Fact]
    public async Task Dropping_in_place_keeps_the_position()
    {
        var (owner, boardId, listId, cards) = await ArrangeAsync("ABCDE");
        // Xóa B, C để D không nằm chính giữa khe. Nếu không, khóa tính lại sẽ tình cờ trùng khóa cũ.
        await SendAsync(HttpMethod.Delete, $"/boards/{boardId}/cards/{cards[1].Id}", owner);
        await SendAsync(HttpMethod.Delete, $"/boards/{boardId}/cards/{cards[2].Id}", owner);

        Assert.Equal(cards[0], await MoveAsync(owner, boardId, cards[0], listId, null), SameCard);
        Assert.Equal(cards[3], await MoveAsync(owner, boardId, cards[3], listId, cards[0]), SameCard);
        Assert.Equal(cards[4], await MoveAsync(owner, boardId, cards[4], listId, cards[3]), SameCard);
    }

    [Fact]
    public async Task Moves_to_another_list()
    {
        var (owner, boardId, _, cards) = await ArrangeAsync("ABC");
        var target = await CreateListAsync(owner, boardId);

        await MoveAsync(owner, boardId, cards[0], target.Id, null);
        await MoveAsync(owner, boardId, cards[2], target.Id, null);
        await MoveAsync(owner, boardId, cards[1], target.Id, cards[2]);

        var board = await GetBoardAsync(owner, boardId);
        Assert.Empty(board.Lists[0].Cards);
        Assert.Equal("CBA", Titles(board.Lists[1].Cards));
    }

    /// <summary>Client chỉ biết card đứng trên. Card người khác vừa chèn vào khe đó không được làm hỏng thứ tự.</summary>
    [Fact]
    public async Task Goes_right_after_the_previous_card_even_if_the_gap_changed()
    {
        var (owner, boardId, listId, cards) = await ArrangeAsync("ABCD");

        await MoveAsync(owner, boardId, cards[2], listId, cards[0]);
        await MoveAsync(owner, boardId, cards[3], listId, cards[0]);

        Assert.Equal("ADCB", Titles((await GetBoardAsync(owner, boardId)).Lists[0].Cards));
    }

    [Fact]
    public async Task Rebalances_the_list_when_the_key_gets_too_long()
    {
        var (owner, boardId, listId, cards) = await ArrangeAsync("ABCD");
        var otherList = await CreateListAsync(owner, boardId);
        var untouched = await CreateCardAsync(owner, boardId, otherList.Id);
        // Dựng sẵn khe đã gần cạn giữa A và B thay vì kéo hơn 100 lần.
        var nearlyFull = cards[0].Position + new string('0', FractionalIndex.MaxLength - cards[0].Position.Length - 1) + "1";
        await WithDbAsync(db => db.Cards
            .Where(x => x.Id == cards[1].Id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Position, nearlyFull), Ct));

        var moved = await MoveAsync(owner, boardId, cards[3], listId, cards[0]);

        var board = await GetBoardAsync(owner, boardId);
        Assert.Equal("ADBC", Titles(board.Lists[0].Cards));
        Assert.Equal(["000001", "000002", "000003", "000004"], board.Lists[0].Cards.Select(x => x.Position));
        Assert.Contains(moved, board.Lists[0].Cards, SameCard);
        Assert.Equal([untouched], board.Lists[1].Cards, SameCard);
    }

    [Fact]
    public async Task Concurrent_moves_and_appends_get_distinct_positions()
    {
        const string titles = "ABCDEFGHIJ";
        var (owner, boardId, _, cards) = await ArrangeAsync(titles);
        var target = await CreateListAsync(owner, boardId);
        var anchor = await CreateCardAsync(owner, boardId, target.Id, "x");

        // Tất cả cùng chen vào sau một card, vừa kéo vừa thêm mới.
        var moves = cards.Select(card => MoveAsync(owner, boardId, card, target.Id, anchor));
        var appends = cards.Select(_ => CreateCardAsync(owner, boardId, target.Id, "x"));
        await Task.WhenAll(moves.Concat(appends));

        var result = (await GetBoardAsync(owner, boardId)).Lists[1].Cards;
        Assert.Equal(21, result.Count);
        Assert.Equal(21, result.Select(x => x.Position).Distinct().Count());
        Assert.Equal(anchor, result[0], SameCard);
    }

    /// <summary>Kéo ngược chiều giữa hai list, lần nào cũng phải đánh lại khóa: dễ deadlock nhất.</summary>
    [Fact]
    public async Task Opposite_moves_that_both_rebalance_do_not_deadlock()
    {
        var (owner, boardId, firstList, firstCards) = await ArrangeAsync("ABCDE");
        var secondList = await CreateListAsync(owner, boardId);
        List<CardDto> secondCards = [];
        foreach (var title in "FGHIJ")
        {
            secondCards.Add(await CreateCardAsync(owner, boardId, secondList.Id, title.ToString()));
        }

        for (var round = 0; round < 10; round++)
        {
            // Card đầu tiên của mỗi list có khóa sát đáy nên chèn lên đầu luôn vượt độ dài cho phép.
            var bottom = new string('0', FractionalIndex.MaxLength - 1) + "1";
            Guid[] heads = [firstCards[0].Id, secondCards[0].Id];
            await WithDbAsync(db => db.Cards
                .Where(x => heads.Contains(x.Id))
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Position, bottom), Ct));
            var (there, back) = round % 2 == 0 ? (secondList.Id, firstList) : (firstList, secondList.Id);

            await Task.WhenAll(
                MoveAsync(owner, boardId, firstCards[4], there, null),
                MoveAsync(owner, boardId, secondCards[4], back, null));
        }

        var board = await GetBoardAsync(owner, boardId);
        Assert.Equal("ABCDE", Titles(board.Lists[0].Cards.OrderBy(x => x.Title)));
        Assert.Equal("FGHIJ", Titles(board.Lists[1].Cards.OrderBy(x => x.Title)));
        Assert.All(board.Lists, list => Assert.Equal(5, list.Cards.Select(x => x.Position).Distinct().Count()));
    }

    [Fact]
    public async Task Previous_card_that_left_the_list_is_a_conflict()
    {
        var (owner, boardId, listId, cards) = await ArrangeAsync("ABC");
        var other = await CreateListAsync(owner, boardId);
        await MoveAsync(owner, boardId, cards[0], other.Id, null);

        var response = await SendMoveAsync(owner, boardId, cards[2].Id, listId, cards[0].Id);

        await ReadAsync<ProblemDetails>(response, HttpStatusCode.Conflict);
        Assert.Equal("BC", Titles((await GetBoardAsync(owner, boardId)).Lists[0].Cards));
    }

    [Fact]
    public async Task Cannot_move_to_or_from_another_board()
    {
        var (owner, boardId, listId, cards) = await ArrangeAsync("A");
        // Cùng một owner: có quyền ở cả hai board vẫn không được kéo xuyên board.
        var otherBoard = await CreateBoardAsync(owner);
        var otherList = await CreateListAsync(owner, otherBoard);

        var toOther = await SendMoveAsync(owner, boardId, cards[0].Id, otherList.Id, null);
        var fromOther = await SendMoveAsync(owner, otherBoard, cards[0].Id, otherList.Id, null);

        Assert.Equal(HttpStatusCode.NotFound, toOther.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, fromOther.StatusCode);
        Assert.Equal([cards[0]], (await GetBoardAsync(owner, boardId)).Lists[0].Cards, SameCard);
        Assert.Equal(listId, cards[0].ListId);
    }

    [Fact]
    public async Task Rejects_invalid_input()
    {
        var (owner, boardId, listId, cards) = await ArrangeAsync("A");
        var url = $"/boards/{boardId}/cards/{cards[0].Id}/move";

        var afterItself = await SendMoveAsync(owner, boardId, cards[0].Id, listId, cards[0].Id);
        var withoutList = await SendAsync(HttpMethod.Post, url, owner, new { });

        await ReadAsync<ValidationProblemDetails>(afterItself, HttpStatusCode.BadRequest);
        await ReadAsync<ValidationProblemDetails>(withoutList, HttpStatusCode.BadRequest);
    }

    /// <summary>Một board có một list, mỗi ký tự là tiêu đề một card.</summary>
    private async Task<(AuthResult Owner, Guid BoardId, Guid ListId, List<CardDto> Cards)> ArrangeAsync(string titles)
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var list = await CreateListAsync(owner, boardId);
        List<CardDto> cards = [];
        foreach (var title in titles)
        {
            cards.Add(await CreateCardAsync(owner, boardId, list.Id, title.ToString()));
        }

        return (owner, boardId, list.Id, cards);
    }

    private async Task<CardDto> MoveAsync(
        AuthResult user, Guid boardId, CardDto card, Guid listId, CardDto? previous) =>
        await ReadAsync<CardDto>(
            await SendMoveAsync(user, boardId, card.Id, listId, previous?.Id), HttpStatusCode.OK);

    private Task<HttpResponseMessage> SendMoveAsync(
        AuthResult user, Guid boardId, Guid cardId, Guid listId, Guid? previousCardId) =>
        SendAsync(HttpMethod.Post, $"/boards/{boardId}/cards/{cardId}/move", user, new { listId, previousCardId });

    private static string Titles(IEnumerable<CardDto> cards) => string.Concat(cards.Select(x => x.Title));
}

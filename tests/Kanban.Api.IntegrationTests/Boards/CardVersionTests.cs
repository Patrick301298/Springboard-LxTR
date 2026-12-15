using System.Net;
using Kanban.Api.IntegrationTests.Infrastructure;
using Kanban.Application.Auth;
using Kanban.Application.Cards;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.IntegrationTests.Boards;

public sealed class CardVersionTests(ApiFixture fixture) : ApiTest(fixture)
{
    [Fact]
    public async Task Stale_version_is_rejected_and_nothing_is_written()
    {
        var (owner, boardId, card) = await ArrangeAsync();
        Assert.Equal(1, card.Version);
        Assert.Equal(HttpStatusCode.NoContent, (await UpdateAsync(owner, boardId, card.Id, "Người thứ nhất", 1)).StatusCode);

        var second = await UpdateAsync(owner, boardId, card.Id, "Người thứ hai", 1);

        await ReadAsync<ProblemDetails>(second, HttpStatusCode.Conflict);
        var saved = await GetCardAsync(owner, boardId);
        Assert.Equal(("Người thứ nhất", 2), (saved.Title, saved.Version));

        // Tải lại, lấy version mới thì sửa được.
        Assert.Equal(HttpStatusCode.NoContent, (await UpdateAsync(owner, boardId, card.Id, "Sửa lại", 2)).StatusCode);
    }

    [Fact]
    public async Task Only_one_of_many_concurrent_edits_wins()
    {
        var (owner, boardId, card) = await ArrangeAsync();

        var results = await Task.WhenAll(Enumerable.Range(0, 10).Select(async i =>
            (Title: $"Sửa {i}", (await UpdateAsync(owner, boardId, card.Id, $"Sửa {i}", 1)).StatusCode)));

        var winner = Assert.Single(results, x => x.StatusCode == HttpStatusCode.NoContent);
        Assert.Equal(9, results.Count(x => x.StatusCode == HttpStatusCode.Conflict));
        var saved = await GetCardAsync(owner, boardId);
        Assert.Equal((winner.Title, 2), (saved.Title, saved.Version));
    }

    /// <summary>Đang gõ mô tả mà ai đó kéo card hay gắn người thì vẫn phải lưu được.</summary>
    [Fact]
    public async Task Moving_and_assigning_do_not_conflict_with_editing()
    {
        var (owner, boardId, card) = await ArrangeAsync();
        var target = await CreateListAsync(owner, boardId);
        var url = $"/boards/{boardId}/cards/{card.Id}";
        await SendAsync(HttpMethod.Post, $"{url}/move", owner, new { listId = target.Id });
        await SendAsync(HttpMethod.Put, $"{url}/assignees/{owner.User.Id}", owner);

        var response = await UpdateAsync(owner, boardId, card.Id, "Sửa", card.Version);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var saved = await GetCardAsync(owner, boardId);
        Assert.Equal((target.Id, "Sửa", 1), (saved.ListId, saved.Title, saved.Assignees.Count));
    }

    private async Task<(AuthResult Owner, Guid BoardId, CardDto Card)> ArrangeAsync()
    {
        var owner = await RegisterAndLoginAsync();
        var boardId = await CreateBoardAsync(owner);
        var list = await CreateListAsync(owner, boardId);
        return (owner, boardId, await CreateCardAsync(owner, boardId, list.Id));
    }

    private Task<HttpResponseMessage> UpdateAsync(AuthResult user, Guid boardId, Guid cardId, string title, int version) =>
        SendAsync(HttpMethod.Put, $"/boards/{boardId}/cards/{cardId}", user, new { title, version });

    private async Task<CardDto> GetCardAsync(AuthResult user, Guid boardId) =>
        Assert.Single((await GetBoardAsync(user, boardId)).Lists.SelectMany(x => x.Cards));
}

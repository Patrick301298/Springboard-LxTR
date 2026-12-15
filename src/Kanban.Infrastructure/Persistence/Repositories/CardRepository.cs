using Kanban.Application.Cards;
using Kanban.Application.Cards.MoveCard;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using Kanban.Domain.Ordering;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence.Repositories;

internal sealed class CardRepository(KanbanDbContext db) : ICardRepository
{
    public async Task<Card?> AppendAsync(
        Guid boardId, Guid listId, Func<string, Card> create, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        // Khóa dòng list, lý do giống ListRepository.AppendAsync. Chỉ khóa một list nên thêm card
        // vào các list khác nhau vẫn chạy song song.
        if (!await LockListAsync(boardId, listId, cancellationToken))
        {
            return null;
        }

        var last = await db.Cards
            .Where(x => x.ListId == listId)
            .OrderByDescending(x => x.Position)
            .Select(x => x.Position)
            .FirstOrDefaultAsync(cancellationToken);

        var card = create(FractionalIndex.After(last));
        db.Cards.Add(card);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return card;
    }

    public async Task<bool> UpdateAsync(
        Guid boardId, Guid cardId, string title, string? description, CancellationToken cancellationToken) =>
        await Find(boardId, cardId).ExecuteUpdateAsync(
            s => s.SetProperty(x => x.Title, title).SetProperty(x => x.Description, description),
            cancellationToken) == 1;

    public async Task<MoveCardResult> MoveAsync(
        Guid boardId, Guid cardId, Guid listId, Guid? previousCardId, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        // Khóa board để các lần kéo trong cùng board chạy lần lượt. Nếu chỉ khóa list đích, hai lần kéo
        // ngược chiều giữa hai list mà cùng phải đánh lại khóa có thể chờ nhau (deadlock).
        // Vẫn cần khóa list, vì AppendAsync chỉ khóa list. Luôn khóa board trước, list sau.
        await db.Database.ExecuteSqlAsync(
            $"SELECT 1 FROM boards WHERE id = {boardId} FOR NO KEY UPDATE", cancellationToken);
        if (!await LockListAsync(boardId, listId, cancellationToken))
        {
            return new MoveCardResult(MoveCardOutcome.ListNotFound);
        }

        var card = await Find(boardId, cardId)
            .Select(x => new CardDto(x.Id, x.ListId, x.Title, x.Description, x.Position))
            .FirstOrDefaultAsync(cancellationToken);
        if (card is null)
        {
            return new MoveCardResult(MoveCardOutcome.CardNotFound);
        }

        // Bỏ chính card đang kéo ra khỏi phép tính, vì nó sắp rời chỗ cũ.
        var others = db.Cards.Where(x => x.ListId == listId && x.Id != cardId);

        string? before = null;
        if (previousCardId is not null)
        {
            before = await others
                .Where(x => x.Id == previousCardId)
                .Select(x => x.Position)
                .FirstOrDefaultAsync(cancellationToken);
            if (before is null)
            {
                return new MoveCardResult(MoveCardOutcome.PreviousCardNotInList);
            }
        }

        // Card đứng sau do server tự tìm, không tin client: có thể ai đó vừa chèn thêm vào khe này.
        var after = await others
            .Where(x => before == null || string.Compare(x.Position, before) > 0)
            .OrderBy(x => x.Position)
            .Select(x => x.Position)
            .FirstOrDefaultAsync(cancellationToken);

        // Thả lại đúng chỗ cũ: giữ nguyên khóa, khỏi làm nó dài ra.
        if (card.ListId == listId
            && string.CompareOrdinal(before, card.Position) < 0
            && (after is null || string.CompareOrdinal(card.Position, after) < 0))
        {
            return new MoveCardResult(MoveCardOutcome.Moved, card);
        }

        var position = FractionalIndex.Between(before, after);
        var updated = await db.Cards.Where(x => x.Id == cardId).ExecuteUpdateAsync(
            s => s.SetProperty(x => x.ListId, listId).SetProperty(x => x.Position, position), cancellationToken);
        if (updated == 0)
        {
            // Xóa card không cần khóa nào ở trên, nên card có thể vừa bị xóa.
            return new MoveCardResult(MoveCardOutcome.CardNotFound);
        }

        if (position.Length > FractionalIndex.MaxLength)
        {
            position = (await RebalanceAsync(listId, cancellationToken))[cardId];
        }

        await transaction.CommitAsync(cancellationToken);
        return new MoveCardResult(MoveCardOutcome.Moved, card with { ListId = listId, Position = position });
    }

    public async Task<bool> DeleteAsync(Guid boardId, Guid cardId, CancellationToken cancellationToken) =>
        await Find(boardId, cardId).ExecuteDeleteAsync(cancellationToken) == 1;

    /// <returns><c>false</c> nếu list không có trong board.</returns>
    private async Task<bool> LockListAsync(Guid boardId, Guid listId, CancellationToken cancellationToken)
    {
        var locked = await db.Lists
            .FromSql($"SELECT * FROM lists WHERE id = {listId} AND board_id = {boardId} FOR NO KEY UPDATE")
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        return locked.Count == 1;
    }

    /// <summary>Cấp lại khóa ngắn cho cả list, giữ nguyên thứ tự. Người gọi phải đang khóa list.</summary>
    private async Task<Dictionary<Guid, string>> RebalanceAsync(Guid listId, CancellationToken cancellationToken)
    {
        var ids = await db.Cards
            .Where(x => x.ListId == listId)
            .OrderBy(x => x.Position)
            .Select(x => x.Id)
            .ToArrayAsync(cancellationToken);

        var positions = new string[ids.Length];
        string? last = null;
        for (var i = 0; i < ids.Length; i++)
        {
            positions[i] = last = FractionalIndex.After(last);
        }

        // Một câu UPDATE cho mọi card, thay vì mỗi card một câu.
        await db.Database.ExecuteSqlAsync(
            $"""
            UPDATE cards SET position = new.position
            FROM unnest({ids}, {positions}) AS new(id, position)
            WHERE cards.id = new.id
            """,
            cancellationToken);

        return ids.Zip(positions).ToDictionary(x => x.First, x => x.Second);
    }

    private IQueryable<Card> Find(Guid boardId, Guid cardId) =>
        db.Cards.Where(x => x.Id == cardId && db.Lists.Any(l => l.Id == x.ListId && l.BoardId == boardId));
}

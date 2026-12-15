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
        var locked = await db.Lists
            .FromSql($"SELECT * FROM lists WHERE id = {listId} AND board_id = {boardId} FOR NO KEY UPDATE")
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        if (locked.Count == 0)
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

    public async Task<bool> DeleteAsync(Guid boardId, Guid cardId, CancellationToken cancellationToken) =>
        await Find(boardId, cardId).ExecuteDeleteAsync(cancellationToken) == 1;

    private IQueryable<Card> Find(Guid boardId, Guid cardId) =>
        db.Cards.Where(x => x.Id == cardId && db.Lists.Any(l => l.Id == x.ListId && l.BoardId == boardId));
}

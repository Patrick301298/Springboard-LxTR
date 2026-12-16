using Kanban.Application.Cards;
using Kanban.Application.Cards.MoveCard;
using Kanban.Application.Cards.UpdateCard;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using Kanban.Domain.Ordering;
using Kanban.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Kanban.Infrastructure.Persistence.Repositories;

internal sealed class CardRepository(KanbanDbContext db) : ICardRepository
{
    public Task<CardContent?> FindContentAsync(Guid boardId, Guid cardId, CancellationToken cancellationToken) =>
        Find(boardId, cardId)
            .Select(x => new CardContent(x.Title, x.Description, x.DueDate))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<Card?> AppendAsync(
        Guid boardId, Guid listId, Func<string, Card> create, CancellationToken cancellationToken)
    {
        db.RequireTransaction();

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

        return card;
    }

    public async Task<UpdateCardOutcome> UpdateAsync(
        Guid boardId,
        Guid cardId,
        string title,
        string? description,
        DateOnly? dueDate,
        int version,
        CancellationToken cancellationToken)
    {
        // So version ngay trong câu UPDATE. Đọc version ra so trước rồi mới ghi thì giữa hai bước vẫn có
        // thể có người khác ghi xen vào.
        var updated = await Find(boardId, cardId)
            .Where(x => x.Version == version)
            .ExecuteUpdateAsync(
                s => s
                    .SetProperty(x => x.Title, title)
                    .SetProperty(x => x.Description, description)
                    .SetProperty(x => x.DueDate, dueDate)
                    .SetProperty(x => x.Version, x => x.Version + 1),
                cancellationToken);
        if (updated == 1)
        {
            return UpdateCardOutcome.Updated;
        }

        return await Find(boardId, cardId).AnyAsync(cancellationToken)
            ? UpdateCardOutcome.VersionMismatch
            : UpdateCardOutcome.CardNotFound;
    }

    public async Task<MoveCardResult> MoveAsync(
        Guid boardId, Guid cardId, Guid listId, Guid? previousCardId, CancellationToken cancellationToken)
    {
        db.RequireTransaction();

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
            .SelectDto(db)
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
            return new MoveCardResult(MoveCardOutcome.Moved, card, card.ListId);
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

        return new MoveCardResult(
            MoveCardOutcome.Moved, card with { ListId = listId, Position = position }, card.ListId);
    }

    public async Task<bool> DeleteAsync(Guid boardId, Guid cardId, CancellationToken cancellationToken) =>
        await Find(boardId, cardId).ExecuteDeleteAsync(cancellationToken) == 1;

    public Task<CardLinkOutcome> AssignAsync(
        Guid boardId, Guid cardId, Guid userId, CancellationToken cancellationToken) =>
        LinkAsync(
            boardId,
            cardId,
            db.BoardMembers.Where(x => x.BoardId == boardId && x.UserId == userId),
            $"""
            INSERT INTO card_assignees (card_id, user_id, board_id) VALUES ({cardId}, {userId}, {boardId})
            ON CONFLICT DO NOTHING
            """,
            cancellationToken);

    public Task<CardUnlinkOutcome> UnassignAsync(
        Guid boardId, Guid cardId, Guid userId, CancellationToken cancellationToken) =>
        UnlinkAsync(
            boardId, cardId, db.CardAssignees.Where(x => x.CardId == cardId && x.UserId == userId), cancellationToken);

    public Task<CardLinkOutcome> AddLabelAsync(
        Guid boardId, Guid cardId, Guid labelId, CancellationToken cancellationToken) =>
        LinkAsync(
            boardId,
            cardId,
            // Khóa ngoại không biết label thuộc board nào, nên phải lọc board ở đây.
            db.Labels.Where(x => x.Id == labelId && x.BoardId == boardId),
            $"INSERT INTO card_labels (card_id, label_id) VALUES ({cardId}, {labelId}) ON CONFLICT DO NOTHING",
            cancellationToken);

    public Task<CardUnlinkOutcome> RemoveLabelAsync(
        Guid boardId, Guid cardId, Guid labelId, CancellationToken cancellationToken) =>
        UnlinkAsync(
            boardId, cardId, db.CardLabels.Where(x => x.CardId == cardId && x.LabelId == labelId), cancellationToken);

    /// <param name="target">Thành viên hoặc label, đã lọc theo board.</param>
    /// <param name="insert">Câu lệnh có ON CONFLICT DO NOTHING, để gắn hai lần vẫn thành công.</param>
    private async Task<CardLinkOutcome> LinkAsync<TTarget>(
        Guid boardId,
        Guid cardId,
        IQueryable<TTarget> target,
        FormattableString insert,
        CancellationToken cancellationToken)
    {
        if (!await Find(boardId, cardId).AnyAsync(cancellationToken))
        {
            return CardLinkOutcome.CardNotFound;
        }

        if (!await target.AnyAsync(cancellationToken))
        {
            return CardLinkOutcome.TargetNotFound;
        }

        try
        {
            return await db.Database.ExecuteSqlAsync(insert, cancellationToken) == 1
                ? CardLinkOutcome.Linked
                : CardLinkOutcome.AlreadyLinked;
        }
        // Card, thành viên hoặc label bị xóa ngay sau khi kiểm tra ở trên.
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            // Phân biệt bằng tên khóa ngoại chứ không query lại: sau lỗi, Postgres từ chối mọi câu lệnh
            // tiếp theo trong cùng transaction.
            return ex.ConstraintName is CardAssigneeConfiguration.CardForeignKeyName
                or CardLabelConfiguration.CardForeignKeyName
                ? CardLinkOutcome.CardNotFound
                : CardLinkOutcome.TargetNotFound;
        }
    }

    private async Task<CardUnlinkOutcome> UnlinkAsync<TLink>(
        Guid boardId, Guid cardId, IQueryable<TLink> link, CancellationToken cancellationToken)
    {
        if (!await Find(boardId, cardId).AnyAsync(cancellationToken))
        {
            return CardUnlinkOutcome.CardNotFound;
        }

        return await link.ExecuteDeleteAsync(cancellationToken) == 1
            ? CardUnlinkOutcome.Unlinked
            : CardUnlinkOutcome.NotLinked;
    }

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

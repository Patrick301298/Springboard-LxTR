using Kanban.Application.Cards;
using Kanban.Application.Cards.MoveCard;
using Kanban.Application.Cards.UpdateCard;
using Kanban.Domain.Boards;

namespace Kanban.Application.Common.Interfaces;

/// <summary>Mọi thao tác đều lọc theo <c>boardId</c>, vì quyền được kiểm tra theo board đó.</summary>
public interface ICardRepository
{
    /// <returns><c>null</c> nếu card không có trong board.</returns>
    Task<CardContent?> FindContentAsync(Guid boardId, Guid cardId, CancellationToken cancellationToken);

    /// <summary>Thêm card vào cuối list. <paramref name="create"/> nhận position đã cấp.</summary>
    /// <returns><c>null</c> nếu list không có trong board.</returns>
    Task<Card?> AppendAsync(
        Guid boardId, Guid listId, Func<string, Card> create, CancellationToken cancellationToken);

    /// <summary>Chỉ ghi nếu card vẫn đang ở <paramref name="version"/>, rồi tăng version.</summary>
    Task<UpdateCardOutcome> UpdateAsync(
        Guid boardId,
        Guid cardId,
        string title,
        string? description,
        DateOnly? dueDate,
        int version,
        CancellationToken cancellationToken);

    /// <summary>Đưa card vào ngay sau <paramref name="previousCardId"/>, hoặc lên đầu list nếu <c>null</c>.</summary>
    Task<MoveCardResult> MoveAsync(
        Guid boardId, Guid cardId, Guid listId, Guid? previousCardId, CancellationToken cancellationToken);

    /// <returns><c>false</c> nếu card không có trong board.</returns>
    Task<bool> DeleteAsync(Guid boardId, Guid cardId, CancellationToken cancellationToken);

    Task<CardLinkOutcome> AssignAsync(Guid boardId, Guid cardId, Guid userId, CancellationToken cancellationToken);

    Task<CardUnlinkOutcome> UnassignAsync(
        Guid boardId, Guid cardId, Guid userId, CancellationToken cancellationToken);

    Task<CardLinkOutcome> AddLabelAsync(Guid boardId, Guid cardId, Guid labelId, CancellationToken cancellationToken);

    Task<CardUnlinkOutcome> RemoveLabelAsync(
        Guid boardId, Guid cardId, Guid labelId, CancellationToken cancellationToken);
}

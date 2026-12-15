using Kanban.Domain.Boards;

namespace Kanban.Application.Common.Interfaces;

/// <summary>Mọi thao tác đều lọc theo <c>boardId</c>, vì quyền được kiểm tra theo board đó.</summary>
public interface ICardRepository
{
    /// <summary>Thêm card vào cuối list. <paramref name="create"/> nhận position đã cấp.</summary>
    /// <returns><c>null</c> nếu list không có trong board.</returns>
    Task<Card?> AppendAsync(
        Guid boardId, Guid listId, Func<string, Card> create, CancellationToken cancellationToken);

    /// <returns><c>false</c> nếu card không có trong board.</returns>
    Task<bool> UpdateAsync(
        Guid boardId, Guid cardId, string title, string? description, CancellationToken cancellationToken);

    /// <returns><c>false</c> nếu card không có trong board.</returns>
    Task<bool> DeleteAsync(Guid boardId, Guid cardId, CancellationToken cancellationToken);
}

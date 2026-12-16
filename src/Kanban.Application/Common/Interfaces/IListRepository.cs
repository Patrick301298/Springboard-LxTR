using Kanban.Domain.Boards;

namespace Kanban.Application.Common.Interfaces;

/// <summary>Mọi thao tác đều lọc theo <c>boardId</c>, vì quyền được kiểm tra theo board đó.</summary>
public interface IListRepository
{
    /// <summary>Thêm list vào cuối board. <paramref name="create"/> nhận position đã cấp.</summary>
    /// <returns><c>null</c> nếu board không còn tồn tại.</returns>
    Task<BoardList?> AppendAsync(Guid boardId, Func<string, BoardList> create, CancellationToken cancellationToken);

    /// <returns><c>null</c> nếu list không có trong board.</returns>
    Task<string?> FindNameAsync(Guid boardId, Guid listId, CancellationToken cancellationToken);

    /// <returns><c>false</c> nếu list không có trong board.</returns>
    Task<bool> RenameAsync(Guid boardId, Guid listId, string name, CancellationToken cancellationToken);

    /// <returns><c>false</c> nếu list không có trong board.</returns>
    Task<bool> DeleteAsync(Guid boardId, Guid listId, CancellationToken cancellationToken);
}

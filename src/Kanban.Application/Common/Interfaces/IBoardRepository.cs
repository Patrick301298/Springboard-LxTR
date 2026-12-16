using Kanban.Application.Boards;
using Kanban.Domain.Boards;

namespace Kanban.Application.Common.Interfaces;

public interface IBoardRepository
{
    Task AddAsync(Board board, CancellationToken cancellationToken);

    /// <returns><c>null</c> nếu board không tồn tại hoặc user không phải thành viên.</returns>
    Task<BoardRole?> GetRoleAsync(Guid boardId, Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<BoardDto>> ListForUserAsync(Guid userId, CancellationToken cancellationToken);

    Task<BoardDetailsDto?> FindForUserAsync(Guid boardId, Guid userId, CancellationToken cancellationToken);

    Task<string?> FindNameAsync(Guid boardId, CancellationToken cancellationToken);

    /// <returns><c>false</c> nếu board không còn tồn tại.</returns>
    Task<bool> RenameAsync(Guid boardId, string name, CancellationToken cancellationToken);

    Task DeleteAsync(Guid boardId, CancellationToken cancellationToken);
}

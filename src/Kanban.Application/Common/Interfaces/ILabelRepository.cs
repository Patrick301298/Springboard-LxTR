using Kanban.Application.Labels;
using Kanban.Domain.Boards;

namespace Kanban.Application.Common.Interfaces;

/// <summary>Mọi thao tác đều lọc theo <c>boardId</c>, vì quyền được kiểm tra theo board đó.</summary>
public interface ILabelRepository
{
    /// <returns><c>null</c> nếu label không có trong board.</returns>
    Task<LabelDto?> FindAsync(Guid boardId, Guid labelId, CancellationToken cancellationToken);

    Task AddAsync(Label label, CancellationToken cancellationToken);

    /// <returns><c>false</c> nếu label không có trong board.</returns>
    Task<bool> UpdateAsync(
        Guid boardId, Guid labelId, string name, LabelColor color, CancellationToken cancellationToken);

    /// <returns><c>false</c> nếu label không có trong board.</returns>
    Task<bool> DeleteAsync(Guid boardId, Guid labelId, CancellationToken cancellationToken);
}

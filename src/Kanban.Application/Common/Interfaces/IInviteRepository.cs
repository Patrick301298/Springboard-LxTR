using Kanban.Application.Invites;
using Kanban.Application.Invites.AcceptInvite;
using Kanban.Domain.Boards;

namespace Kanban.Application.Common.Interfaces;

/// <summary>Link hết hạn được coi như không tồn tại.</summary>
public interface IInviteRepository
{
    Task<InviteDto?> FindForBoardAsync(Guid boardId, DateTimeOffset now, CancellationToken cancellationToken);

    /// <summary>Thay luôn link cũ của board nếu có.</summary>
    Task SaveAsync(BoardInvite invite, CancellationToken cancellationToken);

    Task DeleteAsync(Guid boardId, CancellationToken cancellationToken);

    Task<InvitePreviewDto?> PreviewAsync(
        string token, Guid userId, DateTimeOffset now, CancellationToken cancellationToken);

    /// <summary>Người đã là thành viên thì giữ nguyên role.</summary>
    /// <returns><c>null</c> nếu link không dùng được.</returns>
    Task<AcceptedInvite?> AcceptAsync(
        string token, Guid userId, DateTimeOffset now, CancellationToken cancellationToken);
}

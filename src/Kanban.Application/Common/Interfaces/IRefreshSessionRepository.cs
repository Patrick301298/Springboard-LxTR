using Kanban.Domain.Users;

namespace Kanban.Application.Common.Interfaces;

public interface IRefreshSessionRepository
{
    Task AddAsync(RefreshSession session, CancellationToken cancellationToken);

    Task<RefreshSession?> FindAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Thay hash cũ bằng hash mới và nhớ lại hash cũ, trong một thao tác nguyên tử. Trả về <c>false</c> nếu
    /// hash cũ không còn là hash hiện tại, hoặc phiên đã hết hạn hay bị thu hồi.
    /// </summary>
    Task<bool> TryRotateAsync(
        Guid id, byte[] currentHash, byte[] newHash, DateTimeOffset now, CancellationToken cancellationToken);

    Task RevokeAsync(Guid id, DateTimeOffset now, CancellationToken cancellationToken);
}

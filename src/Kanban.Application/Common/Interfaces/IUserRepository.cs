using Kanban.Domain.Users;

namespace Kanban.Application.Common.Interfaces;

public interface IUserRepository
{
    /// <summary>Lưu user mới. Trả về <c>false</c> nếu email đã tồn tại.</summary>
    Task<bool> TryAddAsync(User user, CancellationToken cancellationToken);
}

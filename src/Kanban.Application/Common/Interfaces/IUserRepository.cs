using Kanban.Domain.Users;

namespace Kanban.Application.Common.Interfaces;

public interface IUserRepository
{
    /// <summary>Lưu user mới. Trả về <c>false</c> nếu email đã tồn tại.</summary>
    Task<bool> TryAddAsync(User user, CancellationToken cancellationToken);

    /// <param name="normalizedEmail">Email đã qua <see cref="User.NormalizeEmail"/>.</param>
    Task<User?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken);

    Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
}

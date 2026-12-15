using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Users;
using Kanban.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Kanban.Infrastructure.Persistence.Repositories;

internal sealed class UserRepository(KanbanDbContext db) : IUserRepository
{
    public async Task<bool> TryAddAsync(User user, CancellationToken cancellationToken)
    {
        db.Users.Add(user);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        // Dựa vào unique index thay vì SELECT trước: hai request song song đều có thể
        // thấy "chưa tồn tại", chỉ DB mới chặn được chắc chắn.
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: UserConfiguration.EmailIndexName
        })
        {
            db.Entry(user).State = EntityState.Detached;
            return false;
        }
    }

    public Task<User?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken) =>
        db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);

    public Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
        db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
}

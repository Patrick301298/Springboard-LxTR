using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence.Repositories;

internal sealed class RefreshSessionRepository(KanbanDbContext db) : IRefreshSessionRepository
{
    public async Task AddAsync(RefreshSession session, CancellationToken cancellationToken)
    {
        db.RefreshSessions.Add(session);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task<RefreshSession?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        db.RefreshSessions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    // Một câu UPDATE có điều kiện: nếu nhiều request cùng gửi một token, Postgres khóa dòng
    // rồi kiểm tra lại WHERE, nên chỉ đúng một request thắng.
    public async Task<bool> TryRotateAsync(
        Guid id, byte[] currentHash, byte[] newHash, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var updated = await db.RefreshSessions
            .Where(x => x.Id == id && x.SecretHash == currentHash && x.RevokedAt == null && x.ExpiresAt > now)
            .ExecuteUpdateAsync(
                s => s
                    .SetProperty(x => x.SecretHash, newHash)
                    .SetProperty(x => x.PreviousSecretHash, currentHash)
                    .SetProperty(x => x.RotatedAt, now),
                cancellationToken);

        return updated == 1;
    }

    public Task RevokeAsync(Guid id, DateTimeOffset now, CancellationToken cancellationToken) =>
        db.RefreshSessions
            .Where(x => x.Id == id && x.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAt, now), cancellationToken);
}

using Kanban.Application.Common.Interfaces;
using Kanban.Application.Members;
using Kanban.Application.Realtime;
using Kanban.Domain.Boards;
using Kanban.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Kanban.Infrastructure.Persistence.Repositories;

internal sealed class MemberRepository(KanbanDbContext db) : IMemberRepository
{
    public async Task<IReadOnlyList<MemberDto>> ListAsync(Guid boardId, CancellationToken cancellationToken) =>
        await (
            from member in db.BoardMembers
            join user in db.Users on member.UserId equals user.Id
            where member.BoardId == boardId
            orderby member.Role == BoardRole.Owner descending, member.JoinedAt, member.UserId
            select new MemberDto(user.Id, user.Email, user.DisplayName, member.Role))
        .ToListAsync(cancellationToken);

    public Task<BoardViewer?> FindViewerAsync(Guid boardId, Guid userId, CancellationToken cancellationToken) => (
            from member in db.BoardMembers
            join user in db.Users on member.UserId equals user.Id
            where member.BoardId == boardId && member.UserId == userId
            select new BoardViewer(user.Id, user.DisplayName))
        .SingleOrDefaultAsync(cancellationToken);

    public async Task<bool> TryAddAsync(BoardMember member, CancellationToken cancellationToken)
    {
        db.BoardMembers.Add(member);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        // Dựa vào khóa chính (board_id, user_id), lý do giống UserRepository.TryAddAsync.
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: BoardMemberConfiguration.PrimaryKeyName
        })
        {
            db.Entry(member).State = EntityState.Detached;
            return false;
        }
    }

    public async Task<bool> TryChangeRoleAsync(
        Guid boardId, Guid userId, BoardRole role, CancellationToken cancellationToken) =>
        await FindExceptOwner(boardId, userId)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Role, role), cancellationToken) == 1;

    public async Task<bool> TryRemoveAsync(Guid boardId, Guid userId, CancellationToken cancellationToken) =>
        await FindExceptOwner(boardId, userId).ExecuteDeleteAsync(cancellationToken) == 1;

    private IQueryable<BoardMember> FindExceptOwner(Guid boardId, Guid userId) =>
        db.BoardMembers.Where(x => x.BoardId == boardId && x.UserId == userId && x.Role != BoardRole.Owner);
}

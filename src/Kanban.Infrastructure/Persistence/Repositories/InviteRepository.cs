using Kanban.Application.Common.Interfaces;
using Kanban.Application.Invites;
using Kanban.Application.Invites.AcceptInvite;
using Kanban.Domain.Boards;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence.Repositories;

internal sealed class InviteRepository(KanbanDbContext db) : IInviteRepository
{
    public Task<InviteDto?> FindForBoardAsync(
        Guid boardId, DateTimeOffset now, CancellationToken cancellationToken) =>
        db.BoardInvites
            .Where(x => x.BoardId == boardId && x.ExpiresAt > now)
            .Select(x => new InviteDto(x.Token, x.Role, x.ExpiresAt))
            .FirstOrDefaultAsync(cancellationToken);

    // Một câu lệnh, nên bấm tạo hai lần cùng lúc cũng không lỗi trùng khóa: link sau cùng thắng.
    public Task SaveAsync(BoardInvite invite, CancellationToken cancellationToken)
    {
        var role = invite.Role.ToString().ToLowerInvariant();
        return db.Database.ExecuteSqlAsync(
            $"""
             INSERT INTO board_invites (board_id, token, role, expires_at)
             VALUES ({invite.BoardId}, {invite.Token}, {role}, {invite.ExpiresAt})
             ON CONFLICT (board_id) DO UPDATE
             SET token = EXCLUDED.token, role = EXCLUDED.role, expires_at = EXCLUDED.expires_at
             """,
            cancellationToken);
    }

    public Task DeleteAsync(Guid boardId, CancellationToken cancellationToken) =>
        db.BoardInvites.Where(x => x.BoardId == boardId).ExecuteDeleteAsync(cancellationToken);

    public Task<InvitePreviewDto?> PreviewAsync(
        string token, Guid userId, DateTimeOffset now, CancellationToken cancellationToken) =>
        (
            from invite in FindUsable(token, now)
            join board in db.Boards on invite.BoardId equals board.Id
            join owner in db.BoardMembers on board.Id equals owner.BoardId
            join user in db.Users on owner.UserId equals user.Id
            where owner.Role == BoardRole.Owner
            select new InvitePreviewDto(
                board.Name,
                user.DisplayName,
                invite.Role,
                db.BoardMembers.Any(x => x.BoardId == board.Id && x.UserId == userId) ? board.Id : null))
        .FirstOrDefaultAsync(cancellationToken);

    public async Task<AcceptedInvite?> AcceptAsync(
        string token, Guid userId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var boardId = await FindUsable(token, now)
            .Select(x => x.BoardId)
            .FirstOrDefaultAsync(cancellationToken);
        if (boardId == Guid.Empty)
        {
            return null;
        }

        // Kiểm tra link ngay trong câu INSERT: link vừa bị tắt hay đổi role giữa chừng thì theo bản mới nhất.
        // DO NOTHING: đã là thành viên thì giữ role cũ, owner không tự hạ quyền mình khi mở link của chính mình.
        var added = await db.Database.ExecuteSqlAsync(
            $"""
             INSERT INTO board_members (board_id, user_id, role, joined_at)
             SELECT board_id, {userId}, role, {now}
             FROM board_invites
             WHERE token = {token} AND expires_at > {now}
             ON CONFLICT (board_id, user_id) DO NOTHING
             """,
            cancellationToken);

        if (added == 1)
        {
            return new AcceptedInvite(boardId, IsNewMember: true);
        }

        return await db.BoardMembers.AnyAsync(x => x.BoardId == boardId && x.UserId == userId, cancellationToken)
            ? new AcceptedInvite(boardId, IsNewMember: false)
            : null;
    }

    private IQueryable<BoardInvite> FindUsable(string token, DateTimeOffset now) =>
        db.BoardInvites.Where(x => x.Token == token && x.ExpiresAt > now);
}

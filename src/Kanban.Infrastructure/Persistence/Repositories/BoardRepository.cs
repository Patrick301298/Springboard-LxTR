using Kanban.Application.Boards;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence.Repositories;

internal sealed class BoardRepository(KanbanDbContext db) : IBoardRepository
{
    public async Task AddAsync(Board board, CancellationToken cancellationToken)
    {
        db.Boards.Add(board);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task<BoardRole?> GetRoleAsync(Guid boardId, Guid userId, CancellationToken cancellationToken) =>
        db.BoardMembers
            .Where(x => x.BoardId == boardId && x.UserId == userId)
            .Select(x => (BoardRole?)x.Role)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<BoardDto>> ListForUserAsync(Guid userId, CancellationToken cancellationToken) =>
        await MembershipsOf(userId)
            .OrderByDescending(x => x.Board.CreatedAt)
            .ThenByDescending(x => x.Board.Id)
            .Select(x => new BoardDto(x.Board.Id, x.Board.Name, x.Role, x.Board.CreatedAt))
            .ToListAsync(cancellationToken);

    public Task<BoardDto?> FindForUserAsync(Guid boardId, Guid userId, CancellationToken cancellationToken) =>
        MembershipsOf(userId)
            .Where(x => x.Board.Id == boardId)
            .Select(x => new BoardDto(x.Board.Id, x.Board.Name, x.Role, x.Board.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<bool> RenameAsync(Guid boardId, string name, CancellationToken cancellationToken)
    {
        var updated = await db.Boards
            .Where(x => x.Id == boardId)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Name, name), cancellationToken);

        return updated == 1;
    }

    // Thành viên bị xóa theo nhờ ON DELETE CASCADE.
    public Task DeleteAsync(Guid boardId, CancellationToken cancellationToken) =>
        db.Boards.Where(x => x.Id == boardId).ExecuteDeleteAsync(cancellationToken);

    private IQueryable<Membership> MembershipsOf(Guid userId) =>
        from member in db.BoardMembers
        join board in db.Boards on member.BoardId equals board.Id
        where member.UserId == userId
        select new Membership { Board = board, Role = member.Role };

    private sealed class Membership
    {
        public required Board Board { get; init; }
        public required BoardRole Role { get; init; }
    }
}

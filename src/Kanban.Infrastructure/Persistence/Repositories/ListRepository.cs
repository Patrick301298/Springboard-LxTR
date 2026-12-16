using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using Kanban.Domain.Ordering;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence.Repositories;

internal sealed class ListRepository(KanbanDbContext db) : IListRepository
{
    public async Task<BoardList?> AppendAsync(
        Guid boardId, Func<string, BoardList> create, CancellationToken cancellationToken)
    {
        db.RequireTransaction();

        // Khóa dòng board để các lần thêm list vào cùng board chạy lần lượt. Nếu không, hai request
        // song song cùng đọc một position cuối và sinh ra hai khóa trùng nhau.
        // NO KEY UPDATE thay vì UPDATE: không chặn các insert chỉ tham chiếu board qua khóa ngoại.
        var locked = await db.Boards
            .FromSql($"SELECT * FROM boards WHERE id = {boardId} FOR NO KEY UPDATE")
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        if (locked.Count == 0)
        {
            return null;
        }

        var last = await db.Lists
            .Where(x => x.BoardId == boardId)
            .OrderByDescending(x => x.Position)
            .Select(x => x.Position)
            .FirstOrDefaultAsync(cancellationToken);

        var list = create(FractionalIndex.After(last));
        db.Lists.Add(list);
        await db.SaveChangesAsync(cancellationToken);

        return list;
    }

    public Task<string?> FindNameAsync(Guid boardId, Guid listId, CancellationToken cancellationToken) =>
        Find(boardId, listId).Select(x => x.Name).FirstOrDefaultAsync(cancellationToken);

    public async Task<bool> RenameAsync(Guid boardId, Guid listId, string name, CancellationToken cancellationToken) =>
        await Find(boardId, listId)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Name, name), cancellationToken) == 1;

    // Card bị xóa theo nhờ ON DELETE CASCADE.
    public async Task<bool> DeleteAsync(Guid boardId, Guid listId, CancellationToken cancellationToken) =>
        await Find(boardId, listId).ExecuteDeleteAsync(cancellationToken) == 1;

    private IQueryable<BoardList> Find(Guid boardId, Guid listId) =>
        db.Lists.Where(x => x.Id == listId && x.BoardId == boardId);
}

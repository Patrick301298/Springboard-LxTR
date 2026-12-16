using Kanban.Application.Common.Interfaces;
using Kanban.Application.Labels;
using Kanban.Domain.Boards;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence.Repositories;

internal sealed class LabelRepository(KanbanDbContext db) : ILabelRepository
{
    public Task<LabelDto?> FindAsync(Guid boardId, Guid labelId, CancellationToken cancellationToken) =>
        Find(boardId, labelId)
            .Select(x => new LabelDto(x.Id, x.Name, x.Color))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AddAsync(Label label, CancellationToken cancellationToken)
    {
        db.Labels.Add(label);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(
        Guid boardId, Guid labelId, string name, LabelColor color, CancellationToken cancellationToken) =>
        await Find(boardId, labelId).ExecuteUpdateAsync(
            s => s.SetProperty(x => x.Name, name).SetProperty(x => x.Color, color), cancellationToken) == 1;

    // card_labels bị xóa theo nhờ ON DELETE CASCADE.
    public async Task<bool> DeleteAsync(Guid boardId, Guid labelId, CancellationToken cancellationToken) =>
        await Find(boardId, labelId).ExecuteDeleteAsync(cancellationToken) == 1;

    private IQueryable<Label> Find(Guid boardId, Guid labelId) =>
        db.Labels.Where(x => x.Id == labelId && x.BoardId == boardId);
}

using Kanban.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence;

internal sealed class UnitOfWork(KanbanDbContext db) : IUnitOfWork
{
    private readonly List<Func<Task>> _afterCommit = [];

    public async Task<T> ExecuteAsync<T>(Func<Task<T>> work, CancellationToken cancellationToken)
    {
        T result;
        // Dispose mà chưa commit thì transaction tự hủy.
        await using (var transaction = await db.Database.BeginTransactionAsync(cancellationToken))
        {
            result = await work();
            await transaction.CommitAsync(cancellationToken);
        }

        foreach (var action in _afterCommit)
        {
            await action();
        }

        return result;
    }

    public void AfterCommit(Func<Task> action) => _afterCommit.Add(action);
}

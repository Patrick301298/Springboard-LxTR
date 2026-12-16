using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kanban.Infrastructure.Persistence;

public static class DatabaseMigrator
{
    /// <summary>Áp dụng các migration còn thiếu. Gọi lại nhiều lần cũng không sao.</summary>
    public static async Task MigrateDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<KanbanDbContext>().Database.MigrateAsync();
    }
}

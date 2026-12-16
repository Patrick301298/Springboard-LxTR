using System.Text.Json;
using System.Text.Json.Serialization;
using Kanban.Application.Activities;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence.Repositories;

internal sealed class ActivityRepository(KanbanDbContext db, ICurrentUser currentUser, TimeProvider timeProvider)
    : IActivityRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    public async Task AddAsync(Guid boardId, ActivityDetails details, CancellationToken cancellationToken)
    {
        db.RequireTransaction();

        // GetType(): không có nó thì chỉ các property của lớp cha được ghi ra.
        var payload = JsonSerializer.Serialize(details, details.GetType(), JsonOptions);
        db.Activities.Add(new Activity(boardId, currentUser.Id, details.Type, payload, timeProvider.GetUtcNow()));
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ActivityDto>> ListAsync(
        Guid boardId, long? before, int limit, CancellationToken cancellationToken)
    {
        // Phân trang theo id thay vì OFFSET: có dòng mới chen vào đầu thì trang sau không bị lặp dòng,
        // và trang thứ 100 vẫn nhanh như trang đầu.
        var rows = await (
                from activity in db.Activities
                join actor in db.Users on activity.ActorId equals actor.Id
                where activity.BoardId == boardId && (before == null || activity.Id < before)
                orderby activity.Id descending
                select new { Activity = activity, actor.DisplayName })
            .AsNoTracking()
            .Take(limit)
            .ToListAsync(cancellationToken);

        return rows.ConvertAll(row => new ActivityDto(
            row.Activity.Id,
            row.Activity.ActorId,
            row.DisplayName,
            row.Activity.Type,
            JsonSerializer.Deserialize<JsonElement>(row.Activity.Payload),
            row.Activity.CreatedAt));
    }
}

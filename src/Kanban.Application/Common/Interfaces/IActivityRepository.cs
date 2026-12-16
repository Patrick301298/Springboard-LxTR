using Kanban.Application.Activities;

namespace Kanban.Application.Common.Interfaces;

public interface IActivityRepository
{
    /// <summary>
    /// Ghi một dòng nhật ký, người làm là user hiện tại. Phải gọi trong transaction của chính thay đổi đó
    /// (xem <see cref="ITransactionalCommand"/>).
    /// </summary>
    Task AddAsync(Guid boardId, ActivityDetails details, CancellationToken cancellationToken);

    /// <summary>Mới nhất đứng đầu.</summary>
    Task<IReadOnlyList<ActivityDto>> ListAsync(
        Guid boardId, long? before, int limit, CancellationToken cancellationToken);
}

using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Activities.ListActivities;

public sealed class ListActivitiesQueryHandler(IActivityRepository activities)
    : IRequestHandler<ListActivitiesQuery, ActivityPageDto>
{
    public const int PageSize = 30;

    public async Task<ActivityPageDto> Handle(ListActivitiesQuery request, CancellationToken cancellationToken)
    {
        // Lấy dư một dòng để biết còn trang sau không, khỏi phải COUNT cả bảng.
        var items = await activities.ListAsync(request.BoardId, request.Before, PageSize + 1, cancellationToken);
        return new ActivityPageDto([.. items.Take(PageSize)], items.Count > PageSize);
    }
}

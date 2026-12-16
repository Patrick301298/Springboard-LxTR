using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Activities.ListActivities;

/// <param name="Before">Chỉ lấy các dòng cũ hơn id này. <c>null</c> là lấy từ dòng mới nhất.</param>
public sealed record ListActivitiesQuery(Guid BoardId, long? Before) : IRequest<ActivityPageDto>, IBoardRequest
{
    public BoardRole RequiredRole => BoardRole.Viewer;
}

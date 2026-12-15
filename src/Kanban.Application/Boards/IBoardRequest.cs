using Kanban.Domain.Boards;

namespace Kanban.Application.Boards;

/// <summary>
/// Mọi command/query thao tác trên một board có sẵn phải implement interface này,
/// <see cref="BoardAuthorizationBehavior{TRequest,TResponse}"/> sẽ kiểm tra quyền.
/// </summary>
public interface IBoardRequest
{
    Guid BoardId { get; }

    BoardRole RequiredRole { get; }
}

using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Boards;

/// <summary>Báo realtime sau khi command đã lưu xong. Command ném lỗi thì không báo gì.</summary>
public sealed class BoardChangedBehavior<TRequest, TResponse>(IBoardNotifier notifier)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IBoardCommand
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var response = await next(cancellationToken);
        await notifier.BoardChangedAsync(request.BoardId);
        return response;
    }
}

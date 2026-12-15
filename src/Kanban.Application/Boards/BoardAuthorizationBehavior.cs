using Kanban.Application.Common.Exceptions;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Boards;

/// <summary>Chặn người không đủ quyền trước khi chạy validator và handler.</summary>
public sealed class BoardAuthorizationBehavior<TRequest, TResponse>(
    IBoardRepository boards,
    ICurrentUser currentUser) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IBoardRequest
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // Người ngoài nhận 404 như thể board không tồn tại, để không dò được id nào có thật.
        var role = await boards.GetRoleAsync(request.BoardId, currentUser.Id, cancellationToken)
            ?? throw BoardErrors.NotFound();

        if (role < request.RequiredRole)
        {
            throw new ForbiddenException("Bạn không có quyền thực hiện thao tác này trên board.");
        }

        return await next(cancellationToken);
    }
}

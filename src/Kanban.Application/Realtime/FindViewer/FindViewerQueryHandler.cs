using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Realtime.FindViewer;

public sealed class FindViewerQueryHandler(IMemberRepository members) : IRequestHandler<FindViewerQuery, BoardViewer?>
{
    public Task<BoardViewer?> Handle(FindViewerQuery request, CancellationToken cancellationToken) =>
        members.FindViewerAsync(request.BoardId, request.UserId, cancellationToken);
}

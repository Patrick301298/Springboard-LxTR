using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Realtime.CanWatchBoard;

public sealed class CanWatchBoardQueryHandler(IBoardRepository boards) : IRequestHandler<CanWatchBoardQuery, bool>
{
    public async Task<bool> Handle(CanWatchBoardQuery request, CancellationToken cancellationToken) =>
        await boards.GetRoleAsync(request.BoardId, request.UserId, cancellationToken) is not null;
}

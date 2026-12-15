using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Boards.GetBoard;

public sealed class GetBoardQueryHandler(IBoardRepository boards, ICurrentUser currentUser)
    : IRequestHandler<GetBoardQuery, BoardDto>
{
    public async Task<BoardDto> Handle(GetBoardQuery request, CancellationToken cancellationToken) =>
        await boards.FindForUserAsync(request.BoardId, currentUser.Id, cancellationToken)
            ?? throw BoardErrors.NotFound();
}

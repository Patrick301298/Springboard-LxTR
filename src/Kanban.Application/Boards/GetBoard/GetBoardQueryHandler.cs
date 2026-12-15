using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Boards.GetBoard;

public sealed class GetBoardQueryHandler(IBoardRepository boards, ICurrentUser currentUser)
    : IRequestHandler<GetBoardQuery, BoardDetailsDto>
{
    public async Task<BoardDetailsDto> Handle(GetBoardQuery request, CancellationToken cancellationToken) =>
        await boards.FindForUserAsync(request.BoardId, currentUser.Id, cancellationToken)
            ?? throw BoardErrors.NotFound();
}

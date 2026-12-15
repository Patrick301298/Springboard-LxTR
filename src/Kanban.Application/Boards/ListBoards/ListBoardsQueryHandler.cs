using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Boards.ListBoards;

public sealed class ListBoardsQueryHandler(IBoardRepository boards, ICurrentUser currentUser)
    : IRequestHandler<ListBoardsQuery, IReadOnlyList<BoardDto>>
{
    public Task<IReadOnlyList<BoardDto>> Handle(ListBoardsQuery request, CancellationToken cancellationToken) =>
        boards.ListForUserAsync(currentUser.Id, cancellationToken);
}

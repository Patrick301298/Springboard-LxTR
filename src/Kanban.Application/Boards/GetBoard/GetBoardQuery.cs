using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Boards.GetBoard;

public sealed record GetBoardQuery(Guid BoardId) : IRequest<BoardDto>, IBoardRequest
{
    public BoardRole RequiredRole => BoardRole.Viewer;
}

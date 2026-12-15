using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Boards.GetBoard;

public sealed record GetBoardQuery(Guid BoardId) : IRequest<BoardDetailsDto>, IBoardRequest
{
    public BoardRole RequiredRole => BoardRole.Viewer;
}

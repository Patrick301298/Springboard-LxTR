using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Boards.DeleteBoard;

public sealed record DeleteBoardCommand(Guid BoardId) : IRequest, IBoardRequest
{
    public BoardRole RequiredRole => BoardRole.Owner;
}

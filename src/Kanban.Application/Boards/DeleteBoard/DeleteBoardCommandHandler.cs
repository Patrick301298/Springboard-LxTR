using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Boards.DeleteBoard;

public sealed class DeleteBoardCommandHandler(IBoardRepository boards) : IRequestHandler<DeleteBoardCommand>
{
    public Task Handle(DeleteBoardCommand request, CancellationToken cancellationToken) =>
        boards.DeleteAsync(request.BoardId, cancellationToken);
}

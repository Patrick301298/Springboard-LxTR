using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Boards.DeleteBoard;

// Không ghi nhật ký: nhật ký thuộc về board nên bị xóa theo.
public sealed class DeleteBoardCommandHandler(IBoardRepository boards) : IRequestHandler<DeleteBoardCommand>
{
    public Task Handle(DeleteBoardCommand request, CancellationToken cancellationToken) =>
        boards.DeleteAsync(request.BoardId, cancellationToken);
}

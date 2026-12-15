using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Boards.RenameBoard;

public sealed class RenameBoardCommandHandler(IBoardRepository boards) : IRequestHandler<RenameBoardCommand>
{
    public async Task Handle(RenameBoardCommand request, CancellationToken cancellationToken)
    {
        // Board có thể bị xóa ngay sau bước kiểm tra quyền.
        if (!await boards.RenameAsync(request.BoardId, Board.NormalizeName(request.Name), cancellationToken))
        {
            throw BoardErrors.NotFound();
        }
    }
}

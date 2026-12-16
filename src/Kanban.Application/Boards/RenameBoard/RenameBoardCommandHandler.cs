using Kanban.Application.Activities;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Boards.RenameBoard;

public sealed class RenameBoardCommandHandler(
    IBoardRepository boards,
    IActivityRepository activities) : IRequestHandler<RenameBoardCommand>
{
    public async Task Handle(RenameBoardCommand request, CancellationToken cancellationToken)
    {
        var name = Board.NormalizeName(request.Name);
        var oldName = await boards.FindNameAsync(request.BoardId, cancellationToken);

        // Board có thể bị xóa ngay sau bước kiểm tra quyền.
        if (oldName is null || !await boards.RenameAsync(request.BoardId, name, cancellationToken))
        {
            throw BoardErrors.NotFound();
        }

        if (name != oldName)
        {
            await activities.AddAsync(request.BoardId, new BoardRenamed(oldName, name), cancellationToken);
        }
    }
}

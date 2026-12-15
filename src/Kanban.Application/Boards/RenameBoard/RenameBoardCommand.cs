using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Boards.RenameBoard;

public sealed record RenameBoardCommand(Guid BoardId, string Name) : IRequest, IBoardCommand
{
    public BoardRole RequiredRole => BoardRole.Editor;
}

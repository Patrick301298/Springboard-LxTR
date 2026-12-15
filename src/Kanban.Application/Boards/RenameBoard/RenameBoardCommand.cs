using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Boards.RenameBoard;

public sealed record RenameBoardCommand(Guid BoardId, string Name) : IRequest, IBoardRequest
{
    public BoardRole RequiredRole => BoardRole.Editor;
}

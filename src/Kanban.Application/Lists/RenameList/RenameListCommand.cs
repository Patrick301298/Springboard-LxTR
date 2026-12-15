using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Lists.RenameList;

public sealed record RenameListCommand(Guid BoardId, Guid ListId, string Name) : IRequest, IBoardCommand
{
    public BoardRole RequiredRole => BoardRole.Editor;
}

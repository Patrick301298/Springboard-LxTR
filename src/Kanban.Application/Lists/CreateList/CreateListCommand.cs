using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Lists.CreateList;

public sealed record CreateListCommand(Guid BoardId, string Name) : IRequest<ListDto>, IBoardRequest
{
    public BoardRole RequiredRole => BoardRole.Editor;
}

using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Lists.DeleteList;

/// <summary>Xóa list cùng mọi card bên trong.</summary>
public sealed record DeleteListCommand(Guid BoardId, Guid ListId) : IRequest, IBoardCommand
{
    public BoardRole RequiredRole => BoardRole.Editor;
}

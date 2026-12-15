using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Invites.DeleteInvite;

/// <summary>Tắt link mời. Người đã vào bằng link vẫn ở lại board.</summary>
public sealed record DeleteInviteCommand(Guid BoardId) : IRequest, IBoardRequest
{
    public BoardRole RequiredRole => BoardRole.Owner;
}

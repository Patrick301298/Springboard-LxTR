using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Members.ChangeMemberRole;

public sealed record ChangeMemberRoleCommand(Guid BoardId, Guid UserId, BoardRole Role) : IRequest, IBoardRequest
{
    public BoardRole RequiredRole => BoardRole.Owner;
}

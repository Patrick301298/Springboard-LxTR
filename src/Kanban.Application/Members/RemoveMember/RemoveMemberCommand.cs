using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Members.RemoveMember;

public sealed record RemoveMemberCommand(Guid BoardId, Guid UserId) : IRequest, IBoardCommand
{
    public BoardRole RequiredRole => BoardRole.Owner;
}

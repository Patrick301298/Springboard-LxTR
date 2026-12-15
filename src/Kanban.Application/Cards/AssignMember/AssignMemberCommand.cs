using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Cards.AssignMember;

/// <summary>Giao card cho một thành viên. Giao lại người đã được giao thì không đổi gì.</summary>
public sealed record AssignMemberCommand(Guid BoardId, Guid CardId, Guid UserId) : IRequest, IBoardCommand
{
    public BoardRole RequiredRole => BoardRole.Editor;
}

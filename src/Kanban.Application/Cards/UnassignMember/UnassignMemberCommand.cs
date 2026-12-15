using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Cards.UnassignMember;

/// <summary>Bỏ giao card. Người đó vốn không được giao thì không đổi gì.</summary>
public sealed record UnassignMemberCommand(Guid BoardId, Guid CardId, Guid UserId) : IRequest, IBoardRequest
{
    public BoardRole RequiredRole => BoardRole.Editor;
}

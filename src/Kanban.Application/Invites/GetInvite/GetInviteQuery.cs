using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Invites.GetInvite;

/// <summary>Link mời hiện tại của board, <c>null</c> nếu chưa có hoặc đã hết hạn.</summary>
public sealed record GetInviteQuery(Guid BoardId) : IRequest<InviteDto?>, IBoardRequest
{
    // Ai thấy link là mời được người khác, nên chỉ owner được xem.
    public BoardRole RequiredRole => BoardRole.Owner;
}

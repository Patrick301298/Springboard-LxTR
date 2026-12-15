using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Invites.CreateInvite;

/// <summary>Tạo link mời mới. Link cũ của board, nếu có, hết hiệu lực ngay.</summary>
public sealed record CreateInviteCommand(Guid BoardId, BoardRole Role) : IRequest<InviteDto>, IBoardRequest
{
    public BoardRole RequiredRole => BoardRole.Owner;
}

using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Members.AddMember;

/// <summary>Thêm người đã có tài khoản vào board. Có hiệu lực ngay, không cần họ chấp nhận.</summary>
public sealed record AddMemberCommand(Guid BoardId, string Email, BoardRole Role) : IRequest<MemberDto>, IBoardCommand
{
    public BoardRole RequiredRole => BoardRole.Owner;
}

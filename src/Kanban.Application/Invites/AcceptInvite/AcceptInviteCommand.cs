using MediatR;

namespace Kanban.Application.Invites.AcceptInvite;

/// <summary>
/// Vào board bằng link mời, trả về id của board. Không phải <see cref="Boards.IBoardRequest"/>: người gọi
/// chưa là thành viên, mã trong link chính là quyền.
/// </summary>
public sealed record AcceptInviteCommand(string Token) : IRequest<AcceptInviteResult>;

public sealed record AcceptInviteResult(Guid BoardId);

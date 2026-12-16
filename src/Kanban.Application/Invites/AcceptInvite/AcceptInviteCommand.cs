using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Invites.AcceptInvite;

/// <summary>
/// Vào board bằng link mời, trả về id của board. Không phải <see cref="Boards.IBoardRequest"/>: người gọi
/// chưa là thành viên, mã trong link chính là quyền.
/// </summary>
public sealed record AcceptInviteCommand(string Token) : IRequest<AcceptInviteResult>, ITransactionalCommand;

public sealed record AcceptInviteResult(Guid BoardId);

/// <param name="IsNewMember"><c>false</c> nếu đã là thành viên từ trước.</param>
public sealed record AcceptedInvite(Guid BoardId, bool IsNewMember);

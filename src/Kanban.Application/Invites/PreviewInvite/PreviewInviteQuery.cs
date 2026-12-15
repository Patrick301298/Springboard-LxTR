using MediatR;

namespace Kanban.Application.Invites.PreviewInvite;

/// <summary>
/// Không phải <see cref="Boards.IBoardRequest"/>: người gọi chưa là thành viên, mã trong link chính là quyền.
/// </summary>
public sealed record PreviewInviteQuery(string Token) : IRequest<InvitePreviewDto>;

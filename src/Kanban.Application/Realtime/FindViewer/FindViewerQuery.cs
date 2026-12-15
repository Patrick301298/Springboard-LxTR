using MediatR;

namespace Kanban.Application.Realtime.FindViewer;

/// <summary>
/// Người xem board qua kết nối realtime, <c>null</c> nếu họ không phải thành viên. Nhận thẳng UserId thay vì
/// implement IBoardRequest, vì ICurrentUser đọc từ HttpContext, thứ không dùng được bên trong SignalR hub.
/// </summary>
public sealed record FindViewerQuery(Guid BoardId, Guid UserId) : IRequest<BoardViewer?>;

using MediatR;

namespace Kanban.Application.Realtime.CanWatchBoard;

/// <summary>
/// Người này có được nhận thông báo realtime của board không. Nhận thẳng UserId thay vì implement
/// IBoardRequest, vì ICurrentUser đọc từ HttpContext, thứ không dùng được bên trong SignalR hub.
/// </summary>
public sealed record CanWatchBoardQuery(Guid BoardId, Guid UserId) : IRequest<bool>;

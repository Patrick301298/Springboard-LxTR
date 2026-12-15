using Kanban.Application.Realtime;

namespace Kanban.Api.Realtime;

/// <summary>Các sự kiện server gửi xuống trình duyệt.</summary>
public interface IBoardClient
{
    Task BoardChanged(BoardChangedMessage message);

    Task PresenceChanged(PresenceChangedMessage message);
}

/// <summary>
/// Chỉ báo là có thay đổi, không kèm dữ liệu: client tải lại qua API, nơi quyền được kiểm tra lại.
/// </summary>
/// <param name="ClientMutationId">Do client gây ra thay đổi gửi lên, để chính nó bỏ qua sự kiện này.</param>
public sealed record BoardChangedMessage(Guid BoardId, Guid? ClientMutationId);

/// <summary>Toàn bộ những người đang xem board, mỗi người một lần dù mở nhiều tab.</summary>
/// <param name="Revision">
/// Luôn tăng. Hai người vào cùng lúc thì hai tin có thể tới sai thứ tự, client bỏ qua tin có số nhỏ hơn.
/// </param>
public sealed record PresenceChangedMessage(Guid BoardId, long Revision, IReadOnlyList<BoardViewer> Viewers);

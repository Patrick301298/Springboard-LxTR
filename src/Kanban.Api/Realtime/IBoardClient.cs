namespace Kanban.Api.Realtime;

/// <summary>Các sự kiện server gửi xuống trình duyệt.</summary>
public interface IBoardClient
{
    Task BoardChanged(BoardChangedMessage message);
}

/// <summary>
/// Chỉ báo là có thay đổi, không kèm dữ liệu: client tải lại qua API, nơi quyền được kiểm tra lại.
/// </summary>
/// <param name="ClientMutationId">Do client gây ra thay đổi gửi lên, để chính nó bỏ qua sự kiện này.</param>
public sealed record BoardChangedMessage(Guid BoardId, Guid? ClientMutationId);

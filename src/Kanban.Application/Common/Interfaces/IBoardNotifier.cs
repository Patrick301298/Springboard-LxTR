namespace Kanban.Application.Common.Interfaces;

public interface IBoardNotifier
{
    /// <summary>
    /// Báo cho những người đang mở board rằng dữ liệu đã đổi. Không ném lỗi và không nhận
    /// CancellationToken: lúc này dữ liệu đã lưu, người gọi ngắt kết nối thì người khác vẫn cần được báo.
    /// </summary>
    Task BoardChangedAsync(Guid boardId);
}

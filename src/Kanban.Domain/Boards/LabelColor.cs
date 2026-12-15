namespace Kanban.Domain.Boards;

/// <summary>
/// Bảng màu cố định thay vì mã hex tự do, để frontend chọn được sắc độ đọc rõ ở cả nền sáng và tối.
/// Bắt đầu từ 1: client quên gửi màu sẽ ra 0 và bị validator chặn.
/// </summary>
public enum LabelColor
{
    Gray = 1,
    Red,
    Orange,
    Yellow,
    Green,
    Blue,
    Purple,
    Pink
}

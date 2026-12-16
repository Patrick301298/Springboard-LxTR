namespace Kanban.Application.Common.Interfaces;

/// <summary>
/// Command chạy trọn trong một transaction: handler ném lỗi thì mọi thứ đã ghi, kể cả nhật ký, đều bị hủy.
/// </summary>
public interface ITransactionalCommand;

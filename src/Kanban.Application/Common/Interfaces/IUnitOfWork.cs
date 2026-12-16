namespace Kanban.Application.Common.Interfaces;

public interface IUnitOfWork
{
    /// <summary>Chạy <paramref name="work"/> trong một transaction, commit nếu không có lỗi.</summary>
    Task<T> ExecuteAsync<T>(Func<Task<T>> work, CancellationToken cancellationToken);

    /// <summary>
    /// Hẹn việc làm sau khi commit. Báo realtime trước khi commit thì người khác tải lại vẫn thấy dữ liệu cũ.
    /// </summary>
    void AfterCommit(Func<Task> action);
}

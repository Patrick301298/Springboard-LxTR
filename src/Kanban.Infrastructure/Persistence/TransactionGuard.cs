using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence;

internal static class TransactionGuard
{
    /// <summary>
    /// Dùng ở nơi có khóa dòng hoặc ghi nhật ký. Thiếu transaction thì khóa nhả ngay sau câu lệnh: code vẫn
    /// chạy nhưng không còn bảo vệ được gì, nên báo lỗi luôn.
    /// </summary>
    public static void RequireTransaction(this KanbanDbContext db)
    {
        if (db.Database.CurrentTransaction is null)
        {
            throw new InvalidOperationException("Thao tác này phải chạy trong transaction.");
        }
    }
}

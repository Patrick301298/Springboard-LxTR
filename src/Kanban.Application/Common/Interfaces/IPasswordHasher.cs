namespace Kanban.Application.Common.Interfaces;

public interface IPasswordHasher
{
    string Hash(string password);

    /// <summary>
    /// Truyền <c>null</c> khi không tìm thấy user: vẫn tốn thời gian hash như thật rồi trả về
    /// <c>false</c>, để thời gian phản hồi không làm lộ email nào đã đăng ký.
    /// </summary>
    bool Verify(string? passwordHash, string password);
}

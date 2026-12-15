namespace Kanban.Domain.Users;

public sealed class User
{
    public const int EmailMaxLength = 254;
    public const int DisplayNameMaxLength = 100;

    public Guid Id { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public string DisplayName { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    // EF Core cũng dùng constructor này: tên tham số khớp với tên property.
    private User(Guid id, string email, string passwordHash, string displayName, DateTimeOffset createdAt)
    {
        Id = id;
        Email = email;
        PasswordHash = passwordHash;
        DisplayName = displayName;
        CreatedAt = createdAt;
    }

    public static User Create(string email, string passwordHash, string displayName, DateTimeOffset createdAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);

        // UUID v7 tăng dần theo thời gian nên chèn vào index B-tree ít phân mảnh hơn v4.
        return new User(Guid.CreateVersion7(createdAt), NormalizeEmail(email), passwordHash, displayName.Trim(), createdAt);
    }

    // Đăng ký và đăng nhập phải chuẩn hóa giống nhau, nên quy tắc chỉ nằm ở đây.
    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}

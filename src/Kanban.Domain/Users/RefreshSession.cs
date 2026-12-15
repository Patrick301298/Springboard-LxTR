namespace Kanban.Domain.Users;

/// <summary>
/// Một phiên đăng nhập. Mỗi lần refresh chỉ thay <see cref="SecretHash"/>, nên secret nào
/// không khớp hash hiện tại tức là token đã dùng rồi (hoặc giả mạo).
/// </summary>
public sealed class RefreshSession
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromDays(14);

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public byte[] SecretHash { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>Tính từ lúc đăng nhập, refresh không gia hạn.</summary>
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }

    private RefreshSession(Guid id, Guid userId, byte[] secretHash, DateTimeOffset createdAt, DateTimeOffset expiresAt)
    {
        Id = id;
        UserId = userId;
        SecretHash = secretHash;
        CreatedAt = createdAt;
        ExpiresAt = expiresAt;
    }

    public static RefreshSession Start(Guid id, Guid userId, byte[] secretHash, DateTimeOffset now) =>
        new(id, userId, secretHash, now, now.Add(Lifetime));
}

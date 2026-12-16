namespace Kanban.Domain.Users;

/// <summary>
/// Một phiên đăng nhập. Mỗi lần refresh thay <see cref="SecretHash"/>, nên secret nào không khớp
/// hash hiện tại tức là token đã dùng rồi (hoặc giả mạo). Riêng secret liền trước còn được chấp
/// nhận thêm <see cref="ReuseGrace"/>, xem <see cref="AcceptsPreviousSecret"/>.
/// </summary>
public sealed class RefreshSession
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromDays(14);

    /// <summary>Đủ cho các request đã gửi đi trước khi trình duyệt nhận được token mới.</summary>
    public static readonly TimeSpan ReuseGrace = TimeSpan.FromSeconds(30);

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public byte[] SecretHash { get; private set; }

    /// <summary>Hash ngay trước lần refresh gần nhất, <c>null</c> nếu chưa refresh lần nào.</summary>
    public byte[]? PreviousSecretHash { get; private set; }
    public DateTimeOffset? RotatedAt { get; private set; }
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

    /// <summary>
    /// Trình duyệt có thể gửi nhiều request cùng lúc với cùng một token. Request đầu tiên xoay
    /// token, các request còn lại mang token vừa cũ đi và không phải là dấu hiệu bị trộm.
    /// </summary>
    public bool AcceptsPreviousSecret(byte[] secretHash, DateTimeOffset now) =>
        RevokedAt is null
        && ExpiresAt > now
        && RotatedAt is { } rotatedAt
        && now - rotatedAt <= ReuseGrace
        && PreviousSecretHash is { } previous
        && previous.AsSpan().SequenceEqual(secretHash);
}

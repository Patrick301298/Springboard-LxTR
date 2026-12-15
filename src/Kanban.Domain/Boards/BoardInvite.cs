namespace Kanban.Domain.Boards;

/// <summary>Link mời vào board. Mỗi board có tối đa một link, tạo lại thì link cũ hết hiệu lực.</summary>
public sealed class BoardInvite(Guid boardId, string token, BoardRole role, DateTimeOffset expiresAt)
{
    public const int TokenMaxLength = 64;

    public static readonly TimeSpan Lifetime = TimeSpan.FromDays(7);

    public Guid BoardId { get; private set; } = boardId;

    /// <summary>
    /// Lưu nguyên văn chứ không hash như refresh token, vì chủ board cần xem và copy lại link.
    /// </summary>
    public string Token { get; private set; } = token;

    public BoardRole Role { get; private set; } = role;
    public DateTimeOffset ExpiresAt { get; private set; } = expiresAt;
}

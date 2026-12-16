using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Users;

namespace Kanban.Application.Auth.Refresh;

/// <param name="RefreshToken">
/// <c>null</c> nếu request đến sau trong một nhóm request cùng gửi một token: request đến trước
/// đã nhận token mới rồi, client phải giữ token đó.
/// </param>
public sealed record RefreshResult(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    string? RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt)
{
    internal static RefreshResult From(AccessToken accessToken, RefreshToken? refreshToken, RefreshSession session) =>
        new(accessToken.Value, accessToken.ExpiresAt, refreshToken?.Value, session.ExpiresAt);

    // Không để token lọt vào log.
    public override string ToString() => nameof(RefreshResult);
}

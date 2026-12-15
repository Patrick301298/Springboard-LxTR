using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Users;

namespace Kanban.Application.Auth;

public sealed record AuthResult(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt,
    UserDto User)
{
    internal static AuthResult From(
        AccessToken accessToken, RefreshToken refreshToken, RefreshSession session, User user) =>
        new(accessToken.Value, accessToken.ExpiresAt, refreshToken.Value, session.ExpiresAt, UserDto.From(user));

    // Không để token lọt vào log.
    public override string ToString() => $"{nameof(AuthResult)} {{ User = {User.Id} }}";
}

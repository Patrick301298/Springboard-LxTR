using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Users;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Kanban.Infrastructure.Security;

internal sealed class AccessTokenGenerator(IOptions<JwtOptions> options, TimeProvider timeProvider)
    : IAccessTokenGenerator
{
    private readonly JsonWebTokenHandler _handler = new();
    private readonly SigningCredentials _credentials =
        new(options.Value.GetSigningKey(), SecurityAlgorithms.HmacSha256);

    public AccessToken Generate(User user)
    {
        var now = timeProvider.GetUtcNow();
        var expiresAt = now.AddMinutes(options.Value.AccessTokenMinutes);

        // Chỉ chứa user id. Quyền theo board đổi được bất cứ lúc nào nên phải đọc từ DB.
        var token = _handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = options.Value.Issuer,
            Audience = options.Value.Audience,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expiresAt.UtcDateTime,
            Claims = new Dictionary<string, object> { [JwtRegisteredClaimNames.Sub] = user.Id.ToString() },
            SigningCredentials = _credentials
        });

        return new AccessToken(token, expiresAt);
    }
}

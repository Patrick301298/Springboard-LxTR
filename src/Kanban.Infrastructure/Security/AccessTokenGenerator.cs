using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Users;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Kanban.Infrastructure.Security;

internal sealed class AccessTokenGenerator(IOptions<JwtOptions> options, TimeProvider timeProvider)
    : IAccessTokenGenerator, IRealtimeTicketGenerator
{
    // Chỉ cần sống đủ để mở kết nối. Ticket nằm trên URL nên có thể lọt vào log của proxy.
    private static readonly TimeSpan TicketLifetime = TimeSpan.FromSeconds(60);

    private readonly JsonWebTokenHandler _handler = new();
    private readonly SigningCredentials _credentials =
        new(options.Value.GetSigningKey(), SecurityAlgorithms.HmacSha256);

    public AccessToken Generate(User user)
    {
        var lifetime = TimeSpan.FromMinutes(options.Value.AccessTokenMinutes);
        return Create(user.Id, options.Value.Audience, lifetime);
    }

    public string GenerateTicket(Guid userId) =>
        Create(userId, options.Value.RealtimeAudience, TicketLifetime).Value;

    private AccessToken Create(Guid userId, string audience, TimeSpan lifetime)
    {
        var now = timeProvider.GetUtcNow();
        var expiresAt = now.Add(lifetime);

        // Chỉ chứa user id. Quyền theo board đổi được bất cứ lúc nào nên phải đọc từ DB.
        var token = _handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = options.Value.Issuer,
            Audience = audience,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expiresAt.UtcDateTime,
            Claims = new Dictionary<string, object> { [JwtRegisteredClaimNames.Sub] = userId.ToString() },
            SigningCredentials = _credentials
        });

        return new AccessToken(token, expiresAt);
    }
}

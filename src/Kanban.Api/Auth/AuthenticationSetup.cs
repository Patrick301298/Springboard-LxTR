using Kanban.Application.Common.Interfaces;
using Kanban.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Kanban.Api.Auth;

public static class AuthenticationSetup
{
    /// <summary>Scheme riêng của SignalR hub, chỉ nhận ticket realtime.</summary>
    public const string RealtimeScheme = "Realtime";

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer()
            .AddJwtBearer(RealtimeScheme);

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwt) => Validate(bearer, jwt.Value, jwt.Value.Audience));

        services.AddOptions<JwtBearerOptions>(RealtimeScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwt) =>
            {
                Validate(bearer, jwt.Value, jwt.Value.RealtimeAudience);
                bearer.Events = new JwtBearerEvents
                {
                    // WebSocket trong trình duyệt không gửi được header Authorization.
                    OnMessageReceived = context =>
                    {
                        context.Token = context.Request.Query["access_token"];
                        return Task.CompletedTask;
                    }
                };
            });

        // Mặc định mọi endpoint đều cần đăng nhập, muốn mở thì ghi rõ [AllowAnonymous].
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();

        return services;
    }

    private static void Validate(JwtBearerOptions bearer, JwtOptions jwt, string audience)
    {
        // Giữ nguyên tên claim "sub", không đổi sang URI kiểu cũ của .NET.
        bearer.MapInboundClaims = false;
        bearer.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Issuer,
            ValidAudience = audience,
            IssuerSigningKey = jwt.GetSigningKey(),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    }
}

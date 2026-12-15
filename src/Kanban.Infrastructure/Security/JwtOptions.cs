using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Kanban.Infrastructure.Security;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; init; } = "";

    [Required]
    public string Audience { get; init; } = "";

    /// <summary>Khóa ký HS256, là secret: đặt bằng user-secrets hoặc biến môi trường.</summary>
    [Required, MinLength(32)]
    public string Key { get; init; } = "";

    [Range(1, 60)]
    public int AccessTokenMinutes { get; init; } = 15;

    public SymmetricSecurityKey GetSigningKey() => new(Encoding.UTF8.GetBytes(Key));
}

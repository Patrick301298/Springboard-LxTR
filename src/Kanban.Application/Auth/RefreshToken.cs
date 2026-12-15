using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace Kanban.Application.Auth;

/// <summary>Refresh token gửi cho client, dạng <c>{sessionId}.{secret}</c>.</summary>
public sealed class RefreshToken
{
    private const int SecretBytes = 32;

    private readonly string _secret;

    private RefreshToken(Guid sessionId, string secret)
    {
        SessionId = sessionId;
        _secret = secret;
    }

    public Guid SessionId { get; }

    public string Value => $"{SessionId:N}.{_secret}";

    // SHA-256 là đủ: secret có 256 bit ngẫu nhiên nên không dò được như password,
    // không cần hash chậm kiểu PBKDF2.
    public byte[] HashSecret() => SHA256.HashData(Encoding.UTF8.GetBytes(_secret));

    public static RefreshToken Create(Guid sessionId) =>
        new(sessionId, Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(SecretBytes)));

    public static RefreshToken? Parse(string value)
    {
        var parts = value.Split('.');
        return parts.Length == 2 && parts[1].Length > 0 && Guid.TryParseExact(parts[0], "N", out var sessionId)
            ? new RefreshToken(sessionId, parts[1])
            : null;
    }
}

using System.Net;
using System.Text;
using Kanban.Api.IntegrationTests.Infrastructure;
using Kanban.Application.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Kanban.Api.IntegrationTests.Auth;

/// <summary>Tự ký token để thử từng điều kiện mà API phải từ chối.</summary>
public sealed class AccessTokenTests(ApiFixture fixture) : ApiTest(fixture)
{
    [Fact]
    public async Task Accepts_token_with_expected_settings()
    {
        // Test đối chứng: nếu token tự ký này không được nhận thì các test từ chối bên dưới vô nghĩa.
        var user = await RegisterAsync();

        var response = await GetMeAsync(CreateToken(user.Id));

        Assert.Equal(user, await ReadAsync<UserDto>(response, HttpStatusCode.OK));
    }

    [Fact]
    public async Task Rejects_missing_token_with_problem_details() =>
        await ReadAsync<ProblemDetails>(await GetMeAsync(null), HttpStatusCode.Unauthorized);

    [Fact]
    public async Task Rejects_expired_token() =>
        await AssertRejectedAsync(userId => CreateToken(userId, expiresIn: TimeSpan.FromMinutes(-1)));

    [Fact]
    public async Task Rejects_token_signed_with_another_key() =>
        await AssertRejectedAsync(userId => CreateToken(userId, key: "mot-khoa-khac-cung-du-dai-32-ky-tu"));

    [Fact]
    public async Task Rejects_unsigned_token() =>
        await AssertRejectedAsync(userId => CreateToken(userId, key: null));

    [Fact]
    public async Task Rejects_wrong_issuer() =>
        await AssertRejectedAsync(userId => CreateToken(userId, issuer: "noi-khac"));

    [Fact]
    public async Task Rejects_wrong_audience() =>
        await AssertRejectedAsync(userId => CreateToken(userId, audience: "noi-khac"));

    private async Task AssertRejectedAsync(Func<Guid, string> createToken)
    {
        var user = await RegisterAsync();
        Assert.Equal(HttpStatusCode.Unauthorized, (await GetMeAsync(createToken(user.Id))).StatusCode);
    }

    private static string CreateToken(
        Guid userId,
        string? key = ApiFixture.JwtKey,
        string issuer = ApiFixture.JwtIssuer,
        string audience = ApiFixture.JwtAudience,
        TimeSpan? expiresIn = null)
    {
        var expires = DateTime.UtcNow.Add(expiresIn ?? TimeSpan.FromMinutes(5));

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = issuer,
            Audience = audience,
            NotBefore = expires.AddHours(-1),
            IssuedAt = expires.AddHours(-1),
            Expires = expires,
            Claims = new Dictionary<string, object> { [JwtRegisteredClaimNames.Sub] = userId.ToString() },
            SigningCredentials = key is null
                ? null
                : new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256)
        });
    }
}

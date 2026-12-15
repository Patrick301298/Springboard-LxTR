using System.Net;
using Kanban.Api.IntegrationTests.Infrastructure;
using Kanban.Application.Auth;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Api.IntegrationTests.Auth;

public sealed class RefreshSessionTests(ApiFixture fixture) : ApiTest(fixture)
{
    [Fact]
    public async Task Rotates_refresh_token_without_extending_the_session()
    {
        var login = await RegisterAndLoginAsync();

        var refreshed = await ReadAsync<AuthResult>(await RefreshAsync(login.RefreshToken), HttpStatusCode.OK);

        Assert.NotEqual(login.RefreshToken, refreshed.RefreshToken);
        // Postgres lưu tới micro giây, .NET tới 100 nano giây.
        Assert.Equal(login.RefreshTokenExpiresAt, refreshed.RefreshTokenExpiresAt, TimeSpan.FromMilliseconds(1));
        Assert.Equal(HttpStatusCode.OK, (await GetMeAsync(refreshed.AccessToken)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await RefreshAsync(refreshed.RefreshToken)).StatusCode);
    }

    [Fact]
    public async Task Reusing_an_old_token_revokes_the_whole_session()
    {
        var login = await RegisterAndLoginAsync();
        var refreshed = await ReadAsync<AuthResult>(await RefreshAsync(login.RefreshToken), HttpStatusCode.OK);

        var reuse = await RefreshAsync(login.RefreshToken);
        var latest = await RefreshAsync(refreshed.RefreshToken);

        Assert.Equal(HttpStatusCode.Unauthorized, reuse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, latest.StatusCode);
    }

    [Fact]
    public async Task Concurrent_refreshes_with_same_token_have_one_winner()
    {
        var login = await RegisterAndLoginAsync();

        var responses = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => RefreshAsync(login.RefreshToken)));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK);
        Assert.Equal(9, responses.Count(r => r.StatusCode == HttpStatusCode.Unauthorized));
    }

    [Fact]
    public async Task Rejects_expired_session()
    {
        var login = await RegisterAndLoginAsync();
        var expired = DateTimeOffset.UtcNow.AddSeconds(-1);
        await WithDbAsync(db => db.RefreshSessions
            .Where(x => x.UserId == login.User.Id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.ExpiresAt, expired), Ct));

        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(login.RefreshToken)).StatusCode);
    }

    [Fact]
    public async Task Logout_revokes_only_the_current_session()
    {
        var laptop = await RegisterAndLoginAsync();
        var phone = await LoginAsync(laptop.User.Email);

        var logout = await PostAsync("/auth/logout", new { refreshToken = laptop.RefreshToken });

        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(laptop.RefreshToken)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await RefreshAsync(phone.RefreshToken)).StatusCode);
    }

    [Theory]
    [InlineData("rac")]
    [InlineData("00000000000000000000000000000000.secret")]
    public async Task Rejects_unknown_token(string refreshToken) =>
        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(refreshToken)).StatusCode);
}

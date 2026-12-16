using System.Net;
using Kanban.Api.IntegrationTests.Infrastructure;
using Kanban.Application.Auth;
using Kanban.Application.Auth.Refresh;
using Kanban.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Api.IntegrationTests.Auth;

public sealed class RefreshSessionTests(ApiFixture fixture) : ApiTest(fixture)
{
    [Fact]
    public async Task Rotates_refresh_token_without_extending_the_session()
    {
        var login = await RegisterAndLoginAsync();

        var refreshed = await RotateAsync(login.RefreshToken);

        Assert.NotEqual(login.RefreshToken, refreshed.RefreshToken);
        // Postgres lưu tới micro giây, .NET tới 100 nano giây.
        Assert.Equal(login.RefreshTokenExpiresAt, refreshed.RefreshTokenExpiresAt, TimeSpan.FromMilliseconds(1));
        Assert.Equal(HttpStatusCode.OK, (await GetMeAsync(refreshed.AccessToken)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await RefreshAsync(refreshed.RefreshToken!)).StatusCode);
    }

    [Fact]
    public async Task Reusing_the_previous_token_right_away_gives_only_an_access_token()
    {
        var login = await RegisterAndLoginAsync();
        var refreshed = await RotateAsync(login.RefreshToken);

        var reuse = await ReadAsync<RefreshResult>(await RefreshAsync(login.RefreshToken), HttpStatusCode.OK);

        Assert.Null(reuse.RefreshToken);
        Assert.Equal(HttpStatusCode.OK, (await GetMeAsync(reuse.AccessToken)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await RefreshAsync(refreshed.RefreshToken!)).StatusCode);
    }

    [Fact]
    public async Task Reusing_the_previous_token_after_the_grace_period_revokes_the_whole_session()
    {
        var login = await RegisterAndLoginAsync();
        var refreshed = await RotateAsync(login.RefreshToken);
        var tooLongAgo = DateTimeOffset.UtcNow - RefreshSession.ReuseGrace - TimeSpan.FromSeconds(1);
        await WithDbAsync(db => db.RefreshSessions
            .Where(x => x.UserId == login.User.Id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.RotatedAt, tooLongAgo), Ct));

        var reuse = await RefreshAsync(login.RefreshToken);

        Assert.Equal(HttpStatusCode.Unauthorized, reuse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(refreshed.RefreshToken!)).StatusCode);
    }

    [Fact]
    public async Task Reusing_a_token_older_than_the_previous_one_revokes_the_whole_session()
    {
        var login = await RegisterAndLoginAsync();
        var second = await RotateAsync(login.RefreshToken);
        var third = await RotateAsync(second.RefreshToken!);

        var reuse = await RefreshAsync(login.RefreshToken);

        Assert.Equal(HttpStatusCode.Unauthorized, reuse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(third.RefreshToken!)).StatusCode);
    }

    [Fact]
    public async Task Grace_period_does_not_outlive_logout()
    {
        var login = await RegisterAndLoginAsync();
        var refreshed = await RotateAsync(login.RefreshToken);
        await PostAsync("/auth/logout", new { refreshToken = refreshed.RefreshToken });

        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(login.RefreshToken)).StatusCode);
    }

    [Fact]
    public async Task Concurrent_refreshes_all_succeed_but_rotate_once()
    {
        var login = await RegisterAndLoginAsync();

        var responses = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => RefreshAsync(login.RefreshToken)));

        var results = await Task.WhenAll(responses.Select(r => ReadAsync<RefreshResult>(r, HttpStatusCode.OK)));
        var rotated = Assert.Single(results, r => r.RefreshToken is not null);
        Assert.Equal(HttpStatusCode.OK, (await RefreshAsync(rotated.RefreshToken!)).StatusCode);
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

    private async Task<RefreshResult> RotateAsync(string refreshToken)
    {
        var result = await ReadAsync<RefreshResult>(await RefreshAsync(refreshToken), HttpStatusCode.OK);
        Assert.NotNull(result.RefreshToken);
        return result;
    }
}

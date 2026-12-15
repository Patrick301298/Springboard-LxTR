using System.Net;
using Kanban.Api.IntegrationTests.Infrastructure;
using Kanban.Application.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.IntegrationTests.Auth;

public sealed class LoginTests(ApiFixture fixture) : ApiTest(fixture)
{
    [Fact]
    public async Task Returns_access_token_that_identifies_the_user()
    {
        var user = await RegisterAsync();

        var login = await LoginAsync(user.Email.ToUpperInvariant());

        Assert.Equal(user, login.User);
        Assert.Equal(user, await ReadAsync<UserDto>(await GetMeAsync(login.AccessToken), HttpStatusCode.OK));
    }

    [Fact]
    public async Task Wrong_password_and_unknown_email_are_indistinguishable()
    {
        var user = await RegisterAsync();

        var wrongPassword = await PostAsync("/auth/login", new { email = user.Email, password = "sai-mat-khau" });
        var unknownEmail = await PostAsync("/auth/login", new { email = NewEmail(), password = "sai-mat-khau" });

        var first = await ReadAsync<ProblemDetails>(wrongPassword, HttpStatusCode.Unauthorized);
        var second = await ReadAsync<ProblemDetails>(unknownEmail, HttpStatusCode.Unauthorized);
        Assert.Equal(first.Title, second.Title);
        Assert.Equal(first.Detail, second.Detail);
    }
}

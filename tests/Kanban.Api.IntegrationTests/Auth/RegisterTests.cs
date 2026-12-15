using System.Net;
using Kanban.Api.IntegrationTests.Infrastructure;
using Kanban.Application.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Api.IntegrationTests.Auth;

public sealed class RegisterTests(ApiFixture fixture) : ApiTest(fixture)
{
    [Fact]
    public async Task Creates_user_with_normalized_email_and_hashed_password()
    {
        var email = NewEmail();

        var response = await PostAsync("/auth/register", new
        {
            email = $" {email.ToUpperInvariant()} ",
            password = Password,
            displayName = " Trường "
        });

        var user = await ReadAsync<UserDto>(response, HttpStatusCode.Created);
        Assert.Equal(email, user.Email);
        Assert.Equal("Trường", user.DisplayName);

        var saved = await WithDbAsync(db => db.Users.SingleAsync(x => x.Id == user.Id, Ct));
        Assert.DoesNotContain(Password, saved.PasswordHash);
    }

    [Fact]
    public async Task Rejects_duplicate_email_ignoring_case()
    {
        var user = await RegisterAsync();

        var response = await PostAsync("/auth/register", new
        {
            email = user.Email.ToUpperInvariant(),
            password = Password,
            displayName = "Khác"
        });

        await ReadAsync<ProblemDetails>(response, HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Concurrent_requests_with_same_email_create_one_user()
    {
        var body = new { email = NewEmail(), password = Password, displayName = "Test" };

        var responses = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => PostAsync("/auth/register", body)));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Equal(9, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
        Assert.Equal(1, await WithDbAsync(db => db.Users.CountAsync(x => x.Email == body.email, Ct)));
    }

    [Theory]
    [InlineData("khong-phai-email", Password, "Test", "Email")]
    [InlineData("a@example.com", "1234567", "Test", "Password")]
    [InlineData("a@example.com", Password, "   ", "DisplayName")]
    [InlineData("a@example.com", null, "Test", "Password")]
    public async Task Rejects_invalid_input(string? email, string? password, string? displayName, string invalidField)
    {
        var response = await PostAsync("/auth/register", new { email, password, displayName });

        var problem = await ReadAsync<ValidationProblemDetails>(response, HttpStatusCode.BadRequest);
        Assert.Equal([invalidField], problem.Errors.Keys);
    }
}

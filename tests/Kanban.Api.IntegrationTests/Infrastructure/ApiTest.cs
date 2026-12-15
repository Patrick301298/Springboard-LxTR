using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Kanban.Application.Auth;
using Kanban.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Kanban.Api.IntegrationTests.Infrastructure;

/// <summary>Lớp cha của mọi integration test: có sẵn HttpClient và các thao tác auth hay dùng.</summary>
public abstract class ApiTest(ApiFixture fixture)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    protected const string Password = "Passw0rd!x";

    protected HttpClient Client { get; } = fixture.Factory.CreateClient();

    protected static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>Mỗi test một email riêng nên các test chạy song song không đụng nhau.</summary>
    protected static string NewEmail() => $"user-{Guid.NewGuid():N}@example.com";

    protected Task<HttpResponseMessage> PostAsync(string url, object body) =>
        Client.PostAsJsonAsync(url, body, Ct);

    protected async Task<UserDto> RegisterAsync(string? email = null)
    {
        var response = await PostAsync(
            "/auth/register", new { email = email ?? NewEmail(), password = Password, displayName = "Test" });
        return await ReadAsync<UserDto>(response, HttpStatusCode.Created);
    }

    protected async Task<AuthResult> LoginAsync(string email)
    {
        var response = await PostAsync("/auth/login", new { email, password = Password });
        return await ReadAsync<AuthResult>(response, HttpStatusCode.OK);
    }

    protected async Task<AuthResult> RegisterAndLoginAsync() => await LoginAsync((await RegisterAsync()).Email);

    protected Task<HttpResponseMessage> RefreshAsync(string refreshToken) =>
        PostAsync("/auth/refresh", new { refreshToken });

    protected Task<HttpResponseMessage> GetMeAsync(string? accessToken) =>
        SendWithTokenAsync(HttpMethod.Get, "/auth/me", accessToken, null);

    /// <param name="user">Người gọi, <c>null</c> là chưa đăng nhập.</param>
    protected Task<HttpResponseMessage> SendAsync(
        HttpMethod method, string url, AuthResult? user, object? body = null) =>
        SendWithTokenAsync(method, url, user?.AccessToken, body);

    private async Task<HttpResponseMessage> SendWithTokenAsync(
        HttpMethod method, string url, string? accessToken, object? body)
    {
        using var request = new HttpRequestMessage(method, url)
        {
            Content = body is null ? null : JsonContent.Create(body)
        };
        if (accessToken is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }

        return await Client.SendAsync(request, Ct);
    }

    protected static async Task<T> ReadAsync<T>(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<T>(JsonOptions, Ct);
        Assert.NotNull(body);
        return body;
    }

    /// <summary>Dùng để dựng hoặc kiểm tra trạng thái không tạo được qua API.</summary>
    protected async Task<T> WithDbAsync<T>(Func<KanbanDbContext, Task<T>> action)
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        return await action(scope.ServiceProvider.GetRequiredService<KanbanDbContext>());
    }
}

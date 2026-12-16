using System.Net;
using Kanban.Api.IntegrationTests.Infrastructure;

namespace Kanban.Api.IntegrationTests;

public sealed class HealthTests(ApiFixture fixture) : ApiTest(fixture)
{
    [Fact]
    public async Task Health_check_needs_no_token()
    {
        var response = await SendAsync(HttpMethod.Get, "/health", user: null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}

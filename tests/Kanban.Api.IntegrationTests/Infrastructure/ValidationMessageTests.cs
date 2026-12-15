using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.IntegrationTests.Infrastructure;

public sealed class ValidationMessageTests(ApiFixture fixture) : ApiTest(fixture)
{
    [Fact]
    public async Task Messages_are_in_vietnamese_with_readable_field_names()
    {
        var owner = await RegisterAndLoginAsync();

        var response = await SendAsync(HttpMethod.Post, "/boards", owner, new { name = " " });

        var problem = await ReadAsync<ValidationProblemDetails>(response, HttpStatusCode.BadRequest);
        // Key giữ tên property để frontend gắn lỗi vào đúng ô nhập.
        Assert.Equal("'Tên board' không được rỗng.", Assert.Single(problem.Errors["Name"]));
    }
}

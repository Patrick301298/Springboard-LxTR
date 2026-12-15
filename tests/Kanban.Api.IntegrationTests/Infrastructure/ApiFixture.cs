using Kanban.Api.IntegrationTests.Infrastructure;
using Kanban.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(ApiFixture))]

namespace Kanban.Api.IntegrationTests.Infrastructure;

/// <summary>
/// Một API và một Postgres dùng chung cho mọi test. DB không được dọn giữa các test,
/// nên mỗi test phải tự tạo dữ liệu riêng (xem <see cref="ApiTest.RegisterAsync"/>).
/// </summary>
public sealed class ApiFixture : IAsyncLifetime
{
    public const string JwtKey = "khoa-chi-dung-cho-test-khong-phai-secret";
    public const string JwtIssuer = "kanban-test-issuer";
    public const string JwtAudience = "kanban-test-audience";

    // Cùng image với docker-compose.yml để hành vi DB giống nhau.
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:16-alpine").Build();
    private WebApplicationFactory<Program>? _factory;

    public WebApplicationFactory<Program> Factory =>
        _factory ?? throw new InvalidOperationException("Fixture chưa khởi tạo.");

    public async ValueTask InitializeAsync()
    {
        await _postgres.StartAsync();

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            // Không dùng Development: môi trường đó nạp user-secrets, có thể trỏ nhầm vào DB dev.
            builder.UseEnvironment("Testing");
            builder.UseSetting("ConnectionStrings:Database", _postgres.GetConnectionString());
            builder.UseSetting("Jwt:Key", JwtKey);
            builder.UseSetting("Jwt:Issuer", JwtIssuer);
            builder.UseSetting("Jwt:Audience", JwtAudience);
            builder.UseSetting("Logging:LogLevel:Default", "Warning");
            // EF log lỗi cả khi trùng email, là tình huống test cố ý tạo ra. Lỗi DB ngoài dự kiến
            // vẫn hiện qua log 500 của ExceptionHandlerMiddleware.
            builder.UseSetting("Logging:LogLevel:Microsoft.EntityFrameworkCore", "None");
        });

        // Chạy migration thật thay vì EnsureCreated, để migration cũng được kiểm tra.
        await using var scope = _factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<KanbanDbContext>().Database.MigrateAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        await _postgres.DisposeAsync();
    }
}

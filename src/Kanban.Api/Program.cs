using System.Text.Json;
using System.Text.Json.Serialization;
using Kanban.Api.Auth;
using Kanban.Api.Middleware;
using Kanban.Api.Realtime;
using Kanban.Application;
using Kanban.Application.Common.Interfaces;
using Kanban.Infrastructure;
using Kanban.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddJwtAuthentication();
// Enum gửi dạng chữ ("owner"). Controller và OpenAPI đọc hai cấu hình JSON khác nhau nên phải đặt cả hai.
var enumConverter = new JsonStringEnumConverter(JsonNamingPolicy.CamelCase);
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(enumConverter));
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(enumConverter));

builder.Services.AddSignalR();
builder.Services.AddSingleton<BoardPresence>();
builder.Services.AddSingleton<IBoardNotifier, SignalRBoardNotifier>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

// Khi deploy, migration chạy thành một bước riêng trước khi bản mới nhận request. Không tự chạy lúc
// khởi động: migration lỗi thì deploy dừng lại và bản cũ vẫn phục vụ.
if (args is ["migrate"])
{
    await app.Services.MigrateDatabaseAsync();
    return;
}

app.UseExceptionHandler();
// Thêm body ProblemDetails cho lỗi không có body, ví dụ 401 do thiếu token.
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

// Không có UseHttpsRedirection: khi deploy, proxy của nền tảng giữ chứng chỉ, tự chuyển http sang https
// rồi gọi vào container bằng http.

app.UseAuthentication();
app.UseAuthorization();

// Chỉ báo process còn sống, cố ý không hỏi DB: nền tảng gọi liên tục sẽ khiến DB serverless không bao giờ
// được ngủ, và DB lỗi thì khởi động lại API cũng không giúp gì.
app.MapHealthChecks("/health").AllowAnonymous();
app.MapControllers();
app.MapHub<BoardHub>(BoardHub.Path);

app.Run();

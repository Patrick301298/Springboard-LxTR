using System.Text.Json;
using System.Text.Json.Serialization;
using Kanban.Api.Auth;
using Kanban.Api.Middleware;
using Kanban.Api.Realtime;
using Kanban.Application;
using Kanban.Application.Common.Interfaces;
using Kanban.Infrastructure;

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

var app = builder.Build();

app.UseExceptionHandler();
// Thêm body ProblemDetails cho lỗi không có body, ví dụ 401 do thiếu token.
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}
else
{
    // Không bật khi dev: Next.js gọi API qua http, nếu bị chuyển sang https thì Node từ chối
    // chứng chỉ dev tự ký.
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<BoardHub>(BoardHub.Path);

app.Run();

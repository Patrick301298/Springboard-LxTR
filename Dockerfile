# Image của API. Build từ thư mục gốc: docker build -t kanban-api .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy riêng các file .csproj để Docker cache được bước restore khi chỉ có code thay đổi.
COPY src/Kanban.Domain/Kanban.Domain.csproj src/Kanban.Domain/
COPY src/Kanban.Application/Kanban.Application.csproj src/Kanban.Application/
COPY src/Kanban.Infrastructure/Kanban.Infrastructure.csproj src/Kanban.Infrastructure/
COPY src/Kanban.Api/Kanban.Api.csproj src/Kanban.Api/
RUN dotnet restore src/Kanban.Api

COPY src/ src/
RUN dotnet publish src/Kanban.Api -c Release --no-restore -p:UseAppHost=false -o /app

# Không dùng bản alpine: bản đó thiếu ICU, mà thông báo lỗi validation cần CultureInfo("vi").
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
# Dùng CMD thay vì ENTRYPOINT để bước migration thay được cả lệnh: dotnet Kanban.Api.dll migrate
CMD ["dotnet", "Kanban.Api.dll"]

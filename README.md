# Springboard

Bảng Kanban cộng tác thời gian thực: kéo thả card, mọi người trong board thấy thay đổi ngay. Springboard là tên sản phẩm, trong code dùng tên kỹ thuật `Kanban`.

Backend .NET 10 (Clean Architecture, EF Core + Npgsql), frontend Next.js trong `web/`, database PostgreSQL 16 chạy bằng Docker Compose.

## Setup database (lần đầu)

### 1. Tạo file `.env` cho Postgres

```bash
copy .env.example .env      # macOS/Linux: cp .env.example .env
```

Mở `.env` và đổi `POSTGRES_PASSWORD`. File `.env` đã được gitignore, không commit.

| Biến | Ý nghĩa | Mặc định trong `.env.example` |
|---|---|---|
| `POSTGRES_USER` | User của DB | `kanban` |
| `POSTGRES_PASSWORD` | Password của DB | `change_me` (phải đổi) |
| `POSTGRES_DB` | Tên database | `kanban` |
| `POSTGRES_PORT` | Cổng trên máy host (trong container luôn là 5432) | `5433` |

### 2. Chạy Postgres

```bash
docker compose up -d
```

DB chỉ bind vào `127.0.0.1:<POSTGRES_PORT>`, máy khác trong mạng không truy cập được.

### 3. Đặt connection string cho API (user-secrets)

API đọc key `ConnectionStrings:Database` trong `src/Kanban.Infrastructure/DependencyInjection.cs`. Giá trị này **không** nằm trong `appsettings*.json` mà lấy từ dotnet user-secrets, để password không bao giờ vào git.

```bash
dotnet user-secrets set "ConnectionStrings:Database" "Host=127.0.0.1;Port=5433;Database=kanban;Username=kanban;Password=<POSTGRES_PASSWORD trong .env>" --project src/Kanban.Api
```

Host, port, database, username và password phải khớp với `.env`.

Kiểm tra lại:

```bash
dotnet user-secrets list --project src/Kanban.Api
```

User-secrets chỉ được nạp khi `ASPNETCORE_ENVIRONMENT=Development`. `launchSettings.json` đã đặt sẵn giá trị này.

Nếu thiếu connection string, API sẽ báo lỗi `Thiếu ConnectionStrings:Database` ngay khi khởi động.

### 4. Áp dụng migration

```bash
dotnet ef database update -p src/Kanban.Infrastructure -s src/Kanban.Api
```

Nếu chưa có công cụ `dotnet ef`: `dotnet tool install --global dotnet-ef`.

### 5. Chạy API

```bash
dotnet watch run --project src/Kanban.Api
```

## Integration test

`dotnet test -c Release` (cần Docker đang chạy). Test dùng Testcontainers để tự tạo một Postgres riêng và tự truyền connection string (`tests/Kanban.Api.IntegrationTests/Infrastructure/ApiFixture.cs`), nên không cần user-secrets và không đụng vào DB dev.

## CI

`.github/workflows/ci.yml` chạy khi push lên `master` và khi mở pull request: build và test backend, build Docker image của API, test, lint và build frontend. Không cần khai báo secret nào.

## Deploy API

`Dockerfile` tạo một image dùng cho hai lệnh:

| Lệnh | Khi nào chạy |
|---|---|
| `dotnet Kanban.Api.dll migrate` | Trước mỗi lần deploy. Áp migration rồi thoát, lỗi thì mã thoát khác 0 |
| `dotnet Kanban.Api.dll` (mặc định) | Chạy API, nghe HTTP ở cổng 8080 |

Biến môi trường, đặt trong phần secret của nền tảng:

| Biến | Giá trị |
|---|---|
| `ConnectionStrings__Database` | Dạng `Host=...;Database=...;Username=...;Password=...;SSL Mode=VerifyFull`. Npgsql không đọc được dạng `postgresql://...` |
| `Jwt__Key` | Ít nhất 32 ký tự ngẫu nhiên, khác với khóa khi dev. Tạo bằng `openssl rand -base64 48` |

- Health check: `GET /health`. Chỉ báo API còn sống, không kiểm tra DB.
- HTTPS do proxy của nền tảng lo, nên phải bật phần chuyển http sang https ở đó.
- **Chỉ chạy một instance API.** Danh sách người đang xem và các group SignalR nằm trong bộ nhớ, chạy nhiều instance cần thêm backplane (Redis).

Chạy thử trên máy (đặt `JWT_KEY` trong `.env` trước). Lệnh này dùng chung DB dev:

```bash
docker compose -f docker-compose.yml -f docker-compose.api.yml up --build
```

## Frontend

Xem [`web/README.md`](web/README.md).

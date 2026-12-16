# Springboard (Kanban realtime, Trello mini)

Tên hiển thị là **Springboard**. Namespace, database, cookie và JWT issuer giữ tên kỹ thuật `Kanban`.

Project portfolio cá nhân để đem đi phỏng vấn. Người làm là developer full-stack (React/TS + .NET), làm vào buổi tối và cuối tuần nên cần chia việc thành lát nhỏ, chạy được end-to-end.

## Stack
- **Backend:** .NET 10 (LTS) Web API, Clean Architecture, EF Core + Npgsql, MediatR (CQRS nhẹ), FluentValidation, SignalR
- **Frontend:** Next.js (App Router) + TypeScript, TanStack Query, Zustand, Tailwind, dnd-kit
- **Database:** PostgreSQL 16 (chạy bằng Docker Compose)
- **Test:** xUnit + Testcontainers (Postgres thật) cho integration test
- **Khác:** JWT + refresh token, GitHub Actions CI

## Cấu trúc repo
```
Kanban/
├─ src/
│  ├─ Kanban.Domain/          # Entity, value object, domain event. Không phụ thuộc gì
│  ├─ Kanban.Application/     # Use case (command/query/handler), interface, DTO, validator
│  ├─ Kanban.Infrastructure/  # EF Core DbContext, migration, repository, JWT
│  └─ Kanban.Api/             # Controller, SignalR Hub + notifier, middleware, DI, Program.cs
├─ tests/                     # Unit + integration test
├─ web/                       # Next.js app
├─ docker-compose.yml
└─ CLAUDE.md
```
Quy tắc phụ thuộc: Domain ← Application ← Infrastructure/Api. Domain không được tham chiếu project nào khác.

## Lệnh thường dùng
- Chạy DB: `docker compose up -d`
- Backend: `dotnet watch run --project src/Kanban.Api`
- Frontend: `cd web && npm run dev` (lần đầu: copy `.env.example` thành `.env.local`)
- Kiểm tra frontend: `cd web && npm test && npm run lint && npm run build`
- Test: `dotnet test -c Release` (cần Docker đang chạy; dùng Release để không đụng file với `dotnet watch`)
- Thêm migration: `dotnet ef migrations add <Ten> -p src/Kanban.Infrastructure -s src/Kanban.Api`
- Áp dụng migration: `dotnet ef database update -p src/Kanban.Infrastructure -s src/Kanban.Api`

## Mô hình dữ liệu (PostgreSQL, snake_case)
`users`, `refresh_sessions(secret_hash)`, `boards`, `board_members(role: owner/editor/viewer)`, `board_invites(token, role, expires_at)`, `lists(position)`, `cards(position, version)`, `card_assignees`, `labels`, `card_labels`, `activities(payload jsonb)`.
- Khóa chính dạng `uuid`, riêng `activities` dùng `bigserial`.
- `position` của list và card là **chuỗi fractional index**, cột dùng collation `"C"`.
- Index bắt buộc: `cards(list_id, position)`, `lists(board_id, position)`, `activities(board_id, id desc)`.

## Quyết định kỹ thuật cốt lõi (không tự ý đổi)
1. **Thứ tự card/list:** fractional indexing (kiểu LexoRank). Chèn giữa hai phần tử chỉ update 1 dòng. Nếu khoảng cách cạn thì rebalance cả list trong một transaction.
2. **Optimistic UI:** client cập nhật ngay khi thả, gọi API ở nền, lỗi thì rollback. Mỗi mutation gửi kèm `clientMutationId`.
3. **Realtime:** SignalR, mỗi board là một group (`board:{id}`). Server phát sự kiện kèm `clientMutationId` để client của chính người thao tác bỏ qua, tránh giật. Sự kiện chỉ báo "board đã đổi", client tải lại qua API. Command làm đổi board phải implement `IBoardCommand` thì mới được báo. Trình duyệt nối thẳng WebSocket tới API bằng ticket 60 giây lấy qua BFF, không dùng access token.
4. **Xung đột:** cột `version` (hoặc `xmin`) trên `cards`. Update lệch version trả `409 Conflict`, client tải lại card.
5. **Phân quyền:** kiểm tra theo `board_members` ở tầng Application, không chỉ ở controller. Command/query trên một board phải implement `IBoardRequest`. Người ngoài board nhận 404 (không lộ board tồn tại), thành viên thiếu role nhận 403.
6. **Auth:** access token ngắn hạn + refresh token xoay vòng, lưu hash refresh token trong DB. Token vừa xoay còn dùng được 30 giây nhưng chỉ nhận về access token (để nhiều request cùng lúc, trên nhiều instance Next, không làm hủy phiên); dùng lại sau đó thì hủy cả phiên. Frontend không để token trong `localStorage`, ưu tiên cookie httpOnly qua BFF/route handler của Next.js.

## Quy ước code
**Backend**
- Mỗi use case một command/query + handler, validator đi kèm bằng FluentValidation.
- Command làm đổi board chạy trong transaction (`ITransactionalCommand`), handler ghi nhật ký bằng `IActivityRepository` trong cùng transaction đó. Việc báo realtime làm sau khi commit (`IUnitOfWork.AfterCommit`).
- Controller mỏng, chỉ gọi `IMediator`. Không viết logic nghiệp vụ trong controller.
- Dùng `async/await` toàn bộ, truyền `CancellationToken`.
- Lỗi trả về dạng ProblemDetails (RFC 7807).
- Không dùng `Include` bừa bãi: query đọc dùng `Select` ra DTO, tránh N+1.
- Tên bảng/cột snake_case (cấu hình bằng `UseSnakeCaseNamingConvention`).

**Frontend**
- Server Component cho trang tĩnh/ngoài (danh sách board). Client Component cho board kéo thả.
- Dữ liệu server qua TanStack Query, state UI cục bộ qua Zustand. Không nhân đôi một nguồn dữ liệu ở hai nơi.
- TypeScript strict, không dùng `any`. Kiểu API tách riêng trong `web/src/types`.
- Component nhỏ, mỗi file một component chính.

**Chung**
- Commit nhỏ, theo Conventional Commits (`feat:`, `fix:`, `refactor:`, `test:`, `docs:`).
- Không commit secret. Dùng `appsettings.Development.json` (đã gitignore) hoặc user-secrets và `.env.local`.

## Phạm vi MVP (không làm thêm khi chưa được yêu cầu)
Có: đăng nhập, tạo board, mời thành viên (email hoặc link), list/card, kéo thả, assignee, due date, label, realtime, activity log.
Chưa làm: checklist, file đính kèm, comment rich text, email notification.

## Lộ trình (cập nhật trạng thái ở đây)
- [x] Tuần 1: khung solution, Docker Postgres, auth JWT, CRUD board/list/card (position đã là chuỗi, tạm chỉ thêm vào cuối), integration test với Testcontainers
- [x] Tuần 2: Next.js login, danh sách board, trang board hiển thị list/card, mời thành viên
- [x] Tuần 3: kéo thả dnd-kit, fractional indexing, optimistic UI + rollback. Sau đó: assignee, due date, label
- [x] Tuần 4: SignalR, `clientMutationId`, version/409, presence (giữ trong bộ nhớ, chỉ đúng với một server API)
- [ ] Tuần 5: activity log (xong), integration test với Testcontainers (xong), CI (xong); deploy, README + sơ đồ + demo GIF (chưa)

## Cách làm việc với tôi (quan trọng)
- Tôi đang **vừa học vừa làm**, mục tiêu là hiểu đủ sâu để trả lời phỏng vấn. Khi đề xuất giải pháp, giải thích ngắn gọn **vì sao** chọn nó và đánh đổi là gì.
- Với phần cốt lõi (fractional indexing, concurrency, SignalR, optimistic UI), mặc định hãy **hướng dẫn và review** thay vì viết sẵn toàn bộ, trừ khi tôi nói "viết giúp". Phần boilerplate (DTO, validator, cấu hình) thì cứ làm luôn.
- Làm theo **lát dọc**: mỗi bước phải chạy được end-to-end trước khi sang bước tiếp.
- Trước khi sửa nhiều file, nói ngắn gọn bạn định làm gì. Sau khi sửa, nhắc tôi chạy lệnh nào để kiểm tra.
- Nếu thấy yêu cầu của tôi sai hướng hoặc có cách tốt hơn, cứ nói thẳng.
- Trả lời bằng tiếng Việt, giữ nguyên thuật ngữ kỹ thuật tiếng Anh.
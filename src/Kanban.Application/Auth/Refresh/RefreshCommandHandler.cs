using Kanban.Application.Common.Exceptions;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Auth.Refresh;

public sealed class RefreshCommandHandler(
    IUserRepository users,
    IRefreshSessionRepository sessions,
    IAccessTokenGenerator accessTokens,
    TimeProvider timeProvider) : IRequestHandler<RefreshCommand, RefreshResult>
{
    public async Task<RefreshResult> Handle(RefreshCommand request, CancellationToken cancellationToken)
    {
        var current = RefreshToken.Parse(request.RefreshToken) ?? throw InvalidToken();
        var session = await sessions.FindAsync(current.SessionId, cancellationToken) ?? throw InvalidToken();
        var user = await users.FindByIdAsync(session.UserId, cancellationToken) ?? throw InvalidToken();

        var next = RefreshToken.Create(session.Id);
        var now = timeProvider.GetUtcNow();

        if (await sessions.TryRotateAsync(
                session.Id, current.HashSecret(), next.HashSecret(), now, cancellationToken))
        {
            return RefreshResult.From(accessTokens.Generate(user), next, session);
        }

        // Đọc lại: bản đọc ở trên có thể là từ trước khi request khác xoay token.
        var latest = await sessions.FindAsync(session.Id, cancellationToken) ?? throw InvalidToken();
        if (!latest.AcceptsPreviousSecret(current.HashSecret(), now))
        {
            // Token cũ bị dùng lại: có thể đã bị đánh cắp, mà không biết bên nào là chủ thật,
            // nên hủy cả phiên. Không truyền cancellationToken để kẻ gọi không né được bằng
            // cách ngắt kết nối.
            await sessions.RevokeAsync(session.Id, now, CancellationToken.None);
            throw InvalidToken();
        }

        // Không phát thêm refresh token: mỗi phiên chỉ có một token hợp lệ để xoay tiếp, nếu không
        // thì giữ token trộm được sẽ xoay song song với chủ thật mà không bao giờ bị phát hiện.
        return RefreshResult.From(accessTokens.Generate(user), refreshToken: null, latest);
    }

    private static UnauthorizedException InvalidToken() => new("Phiên đăng nhập không hợp lệ hoặc đã hết hạn.");
}

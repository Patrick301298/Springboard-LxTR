using Kanban.Application.Common.Exceptions;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Auth.Refresh;

public sealed class RefreshCommandHandler(
    IUserRepository users,
    IRefreshSessionRepository sessions,
    IAccessTokenGenerator accessTokens,
    TimeProvider timeProvider) : IRequestHandler<RefreshCommand, AuthResult>
{
    public async Task<AuthResult> Handle(RefreshCommand request, CancellationToken cancellationToken)
    {
        var current = RefreshToken.Parse(request.RefreshToken) ?? throw InvalidToken();
        var session = await sessions.FindAsync(current.SessionId, cancellationToken) ?? throw InvalidToken();
        var user = await users.FindByIdAsync(session.UserId, cancellationToken) ?? throw InvalidToken();

        var next = RefreshToken.Create(session.Id);
        var now = timeProvider.GetUtcNow();

        if (!await sessions.TryRotateAsync(
                session.Id, current.HashSecret(), next.HashSecret(), now, cancellationToken))
        {
            // Token cũ bị dùng lại: có thể đã bị đánh cắp, mà không biết bên nào là chủ thật,
            // nên hủy cả phiên. Không truyền cancellationToken để kẻ gọi không né được bằng
            // cách ngắt kết nối.
            await sessions.RevokeAsync(session.Id, now, CancellationToken.None);
            throw InvalidToken();
        }

        return AuthResult.From(accessTokens.Generate(user), next, session, user);
    }

    private static UnauthorizedException InvalidToken() => new("Phiên đăng nhập không hợp lệ hoặc đã hết hạn.");
}

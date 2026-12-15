using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Auth.Logout;

/// <summary>Luôn thành công, kể cả khi token sai hoặc phiên đã hủy, để client gọi lại thoải mái.</summary>
public sealed class LogoutCommandHandler(
    IRefreshSessionRepository sessions,
    TimeProvider timeProvider) : IRequestHandler<LogoutCommand>
{
    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        // Không cần so secret: sessionId là ngẫu nhiên và chỉ nằm trong refresh token.
        if (RefreshToken.Parse(request.RefreshToken) is { } token)
        {
            await sessions.RevokeAsync(token.SessionId, timeProvider.GetUtcNow(), cancellationToken);
        }
    }
}

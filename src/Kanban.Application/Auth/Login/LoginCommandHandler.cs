using Kanban.Application.Common.Exceptions;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Users;
using MediatR;

namespace Kanban.Application.Auth.Login;

public sealed class LoginCommandHandler(
    IUserRepository users,
    IRefreshSessionRepository sessions,
    IPasswordHasher passwordHasher,
    IAccessTokenGenerator accessTokens,
    TimeProvider timeProvider) : IRequestHandler<LoginCommand, AuthResult>
{
    public async Task<AuthResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await users.FindByEmailAsync(User.NormalizeEmail(request.Email), cancellationToken);

        // Sai email và sai password phải trả về giống hệt nhau.
        if (!passwordHasher.Verify(user?.PasswordHash, request.Password) || user is null)
        {
            throw new UnauthorizedException("Email hoặc mật khẩu không đúng.");
        }

        var refreshToken = RefreshToken.Create(Guid.NewGuid());
        var session = RefreshSession.Start(
            refreshToken.SessionId, user.Id, refreshToken.HashSecret(), timeProvider.GetUtcNow());
        await sessions.AddAsync(session, cancellationToken);

        return AuthResult.From(accessTokens.Generate(user), refreshToken, session, user);
    }
}

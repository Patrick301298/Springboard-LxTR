using FluentValidation;
using Kanban.Domain.Users;

namespace Kanban.Application.Auth.Login;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        // Không kiểm tra độ mạnh password ở đây: đó là quy tắc lúc đăng ký.
        RuleFor(x => x.Email).NotEmpty().MaximumLength(User.EmailMaxLength).WithName("Email");
        RuleFor(x => x.Password).NotEmpty().MaximumLength(128).WithName("Mật khẩu");
    }
}

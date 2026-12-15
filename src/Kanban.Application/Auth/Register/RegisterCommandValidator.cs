using FluentValidation;
using Kanban.Domain.Users;

namespace Kanban.Application.Auth.Register;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(User.EmailMaxLength).WithName("Email");
        // Chặn trên để không ai bắt server hash một chuỗi khổng lồ.
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(128).WithName("Mật khẩu");
        RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(User.DisplayNameMaxLength).WithName("Tên hiển thị");
    }
}

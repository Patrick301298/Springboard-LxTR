using FluentValidation;
using Kanban.Domain.Users;

namespace Kanban.Application.Members.AddMember;

public sealed class AddMemberCommandValidator : AbstractValidator<AddMemberCommand>
{
    public AddMemberCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().MaximumLength(User.EmailMaxLength).WithName("Email");
        RuleFor(x => x.Role).AssignableRole();
    }
}

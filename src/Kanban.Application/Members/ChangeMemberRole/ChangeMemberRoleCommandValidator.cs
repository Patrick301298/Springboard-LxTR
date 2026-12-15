using FluentValidation;

namespace Kanban.Application.Members.ChangeMemberRole;

public sealed class ChangeMemberRoleCommandValidator : AbstractValidator<ChangeMemberRoleCommand>
{
    public ChangeMemberRoleCommandValidator() => RuleFor(x => x.Role).AssignableRole();
}

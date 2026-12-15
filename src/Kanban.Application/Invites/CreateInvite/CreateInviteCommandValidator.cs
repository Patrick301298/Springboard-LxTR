using FluentValidation;
using Kanban.Application.Members;

namespace Kanban.Application.Invites.CreateInvite;

public sealed class CreateInviteCommandValidator : AbstractValidator<CreateInviteCommand>
{
    public CreateInviteCommandValidator() => RuleFor(x => x.Role).AssignableRole();
}

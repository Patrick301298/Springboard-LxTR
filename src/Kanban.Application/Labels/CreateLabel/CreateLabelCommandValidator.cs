using FluentValidation;

namespace Kanban.Application.Labels.CreateLabel;

public sealed class CreateLabelCommandValidator : AbstractValidator<CreateLabelCommand>
{
    public CreateLabelCommandValidator()
    {
        RuleFor(x => x.Name).ValidLabelName();
        RuleFor(x => x.Color).ValidLabelColor();
    }
}

using FluentValidation;

namespace Kanban.Application.Labels.UpdateLabel;

public sealed class UpdateLabelCommandValidator : AbstractValidator<UpdateLabelCommand>
{
    public UpdateLabelCommandValidator()
    {
        RuleFor(x => x.Name).ValidLabelName();
        RuleFor(x => x.Color).ValidLabelColor();
    }
}

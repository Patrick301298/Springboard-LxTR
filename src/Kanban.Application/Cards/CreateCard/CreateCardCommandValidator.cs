using FluentValidation;
using Kanban.Domain.Boards;

namespace Kanban.Application.Cards.CreateCard;

public sealed class CreateCardCommandValidator : AbstractValidator<CreateCardCommand>
{
    public CreateCardCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(Card.TitleMaxLength).WithName("Tiêu đề");
        RuleFor(x => x.Description).MaximumLength(Card.DescriptionMaxLength).WithName("Mô tả");
    }
}

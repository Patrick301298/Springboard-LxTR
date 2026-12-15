using FluentValidation;
using Kanban.Domain.Boards;

namespace Kanban.Application.Cards.UpdateCard;

public sealed class UpdateCardCommandValidator : AbstractValidator<UpdateCardCommand>
{
    public UpdateCardCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(Card.TitleMaxLength).WithName("Tiêu đề");
        RuleFor(x => x.Description).MaximumLength(Card.DescriptionMaxLength).WithName("Mô tả");
    }
}

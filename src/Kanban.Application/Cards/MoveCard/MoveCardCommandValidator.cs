using FluentValidation;

namespace Kanban.Application.Cards.MoveCard;

public sealed class MoveCardCommandValidator : AbstractValidator<MoveCardCommand>
{
    public MoveCardCommandValidator()
    {
        RuleFor(x => x.ListId).NotEmpty().WithName("List đích");
        RuleFor(x => x.PreviousCardId)
            .Must((command, previousCardId) => previousCardId != command.CardId)
            .WithMessage("Card không thể đứng sau chính nó.");
    }
}

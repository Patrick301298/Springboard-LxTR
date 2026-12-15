using FluentValidation;
using Kanban.Domain.Boards;

namespace Kanban.Application.Cards.UpdateCard;

public sealed class UpdateCardCommandValidator : AbstractValidator<UpdateCardCommand>
{
    public UpdateCardCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(Card.TitleMaxLength).WithName("Tiêu đề");
        RuleFor(x => x.Description).MaximumLength(Card.DescriptionMaxLength).WithName("Mô tả");
        // Quên gửi thì ra 0. Báo 400 rõ ràng, thay vì 409 làm client tưởng có người khác vừa sửa.
        RuleFor(x => x.Version).GreaterThan(0).WithName("Version");
    }
}

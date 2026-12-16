using Kanban.Application.Activities;
using Kanban.Application.Boards;
using Kanban.Application.Common.Exceptions;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Cards.UpdateCard;

public sealed class UpdateCardCommandHandler(
    ICardRepository cards,
    IActivityRepository activities) : IRequestHandler<UpdateCardCommand>
{
    public async Task Handle(UpdateCardCommand request, CancellationToken cancellationToken)
    {
        var content = new CardContent(
            Card.NormalizeTitle(request.Title), Card.NormalizeDescription(request.Description), request.DueDate);

        // Đọc trước rồi mới ghi vẫn an toàn: nội dung chỉ đổi cùng với version, nên nếu câu UPDATE bên dưới khớp
        // version thì đây đúng là nội dung mà nó ghi đè lên.
        var old = await cards.FindContentAsync(request.BoardId, request.CardId, cancellationToken)
            ?? throw BoardErrors.CardNotFound();

        var outcome = await cards.UpdateAsync(
            request.BoardId,
            request.CardId,
            content.Title,
            content.Description,
            content.DueDate,
            request.Version,
            cancellationToken);

        switch (outcome)
        {
            case UpdateCardOutcome.CardNotFound:
                throw BoardErrors.CardNotFound();
            case UpdateCardOutcome.VersionMismatch:
                throw new ConflictException("Card vừa được người khác sửa. Hãy tải lại rồi sửa tiếp.");
        }

        if (content != old)
        {
            var details = new CardUpdated(
                request.CardId,
                old.Title,
                content.Title == old.Title ? null : content.Title,
                content.Description != old.Description,
                content.DueDate != old.DueDate,
                content.DueDate);
            await activities.AddAsync(request.BoardId, details, cancellationToken);
        }
    }
}

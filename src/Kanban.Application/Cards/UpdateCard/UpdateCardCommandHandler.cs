using Kanban.Application.Boards;
using Kanban.Application.Common.Exceptions;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Cards.UpdateCard;

public sealed class UpdateCardCommandHandler(ICardRepository cards) : IRequestHandler<UpdateCardCommand>
{
    public async Task Handle(UpdateCardCommand request, CancellationToken cancellationToken)
    {
        var outcome = await cards.UpdateAsync(
            request.BoardId,
            request.CardId,
            Card.NormalizeTitle(request.Title),
            Card.NormalizeDescription(request.Description),
            request.DueDate,
            request.Version,
            cancellationToken);

        switch (outcome)
        {
            case UpdateCardOutcome.CardNotFound:
                throw BoardErrors.CardNotFound();
            case UpdateCardOutcome.VersionMismatch:
                throw new ConflictException("Card vừa được người khác sửa. Hãy tải lại rồi sửa tiếp.");
        }
    }
}

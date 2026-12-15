using Kanban.Application.Boards;
using Kanban.Application.Common.Exceptions;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Cards.MoveCard;

public sealed class MoveCardCommandHandler(ICardRepository cards) : IRequestHandler<MoveCardCommand, CardDto>
{
    public async Task<CardDto> Handle(MoveCardCommand request, CancellationToken cancellationToken)
    {
        var result = await cards.MoveAsync(
            request.BoardId, request.CardId, request.ListId, request.PreviousCardId, cancellationToken);

        return result.Outcome switch
        {
            MoveCardOutcome.Moved => result.Card!,
            MoveCardOutcome.ListNotFound => throw BoardErrors.ListNotFound(),
            MoveCardOutcome.CardNotFound => throw BoardErrors.CardNotFound(),
            // 409 chứ không phải 404: người gọi đang nhìn board cũ, tải lại rồi kéo lại là được.
            MoveCardOutcome.PreviousCardNotInList =>
                throw new ConflictException("List vừa thay đổi. Hãy tải lại board rồi thử lại."),
            _ => throw new InvalidOperationException($"Kết quả không xác định: {result.Outcome}.")
        };
    }
}

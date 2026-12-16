using Kanban.Application.Activities;
using Kanban.Application.Boards;
using Kanban.Application.Common.Exceptions;
using Kanban.Application.Common.Interfaces;
using MediatR;

namespace Kanban.Application.Cards.MoveCard;

public sealed class MoveCardCommandHandler(
    ICardRepository cards,
    IListRepository lists,
    IActivityRepository activities) : IRequestHandler<MoveCardCommand, CardDto>
{
    public async Task<CardDto> Handle(MoveCardCommand request, CancellationToken cancellationToken)
    {
        var result = await cards.MoveAsync(
            request.BoardId, request.CardId, request.ListId, request.PreviousCardId, cancellationToken);

        var card = result.Outcome switch
        {
            MoveCardOutcome.Moved => result.Card!,
            MoveCardOutcome.ListNotFound => throw BoardErrors.ListNotFound(),
            MoveCardOutcome.CardNotFound => throw BoardErrors.CardNotFound(),
            // 409 chứ không phải 404: người gọi đang nhìn board cũ, tải lại rồi kéo lại là được.
            MoveCardOutcome.PreviousCardNotInList =>
                throw new ConflictException("List vừa thay đổi. Hãy tải lại board rồi thử lại."),
            _ => throw new InvalidOperationException($"Kết quả không xác định: {result.Outcome}.")
        };

        // Chỉ ghi khi card sang list khác. Đổi thứ tự trong cùng list xảy ra liên tục, ghi lại sẽ làm
        // nhật ký đầy những dòng không ai cần đọc.
        if (result.FromListId is { } fromListId && fromListId != card.ListId)
        {
            var from = await lists.FindNameAsync(request.BoardId, fromListId, cancellationToken)
                ?? throw BoardErrors.ListNotFound();
            var to = await lists.FindNameAsync(request.BoardId, card.ListId, cancellationToken)
                ?? throw BoardErrors.ListNotFound();
            await activities.AddAsync(
                request.BoardId, new CardMoved(card.Id, card.Title, from, to), cancellationToken);
        }

        return card;
    }
}

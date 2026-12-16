namespace Kanban.Application.Cards.MoveCard;

public enum MoveCardOutcome
{
    Moved,
    ListNotFound,
    CardNotFound,

    /// <summary>Card làm mốc đã bị xóa hoặc chuyển sang list khác.</summary>
    PreviousCardNotInList
}

/// <param name="Card">Card sau khi di chuyển, chỉ có khi <see cref="MoveCardOutcome.Moved"/>.</param>
/// <param name="FromListId">List trước khi di chuyển, chỉ có khi <see cref="MoveCardOutcome.Moved"/>.</param>
public sealed record MoveCardResult(MoveCardOutcome Outcome, CardDto? Card = null, Guid? FromListId = null);

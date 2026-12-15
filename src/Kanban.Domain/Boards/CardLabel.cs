namespace Kanban.Domain.Boards;

public sealed class CardLabel(Guid cardId, Guid labelId)
{
    public Guid CardId { get; private set; } = cardId;
    public Guid LabelId { get; private set; } = labelId;
}

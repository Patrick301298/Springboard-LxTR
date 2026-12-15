namespace Kanban.Application.Cards.UpdateCard;

public enum UpdateCardOutcome
{
    Updated,
    CardNotFound,

    /// <summary>Card đã được sửa từ sau khi người gọi đọc nó. Không có gì bị ghi.</summary>
    VersionMismatch
}

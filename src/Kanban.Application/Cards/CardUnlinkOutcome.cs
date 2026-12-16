namespace Kanban.Application.Cards;

/// <summary>Kết quả gỡ một thành viên hoặc label khỏi card.</summary>
public enum CardUnlinkOutcome
{
    Unlinked,

    /// <summary>Vốn không gắn. Vẫn là thành công, chỉ là không có gì thay đổi.</summary>
    NotLinked,
    CardNotFound
}

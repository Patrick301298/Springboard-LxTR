namespace Kanban.Application.Cards;

/// <summary>Kết quả gắn một thành viên hoặc label vào card.</summary>
public enum CardLinkOutcome
{
    Linked,

    /// <summary>Đã gắn từ trước. Vẫn là thành công, chỉ là không có gì thay đổi.</summary>
    AlreadyLinked,
    CardNotFound,

    /// <summary>Thành viên hoặc label không có trong board.</summary>
    TargetNotFound
}

namespace Kanban.Application.Cards;

/// <summary>Kết quả gắn một thành viên hoặc label vào card.</summary>
public enum CardLinkOutcome
{
    /// <summary>Đã gắn, kể cả khi trước đó đã gắn rồi.</summary>
    Linked,
    CardNotFound,

    /// <summary>Thành viên hoặc label không có trong board.</summary>
    TargetNotFound
}

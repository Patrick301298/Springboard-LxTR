using System.Text.Json.Serialization;
using Kanban.Domain.Boards;

namespace Kanban.Application.Activities;

/// <summary>
/// Nội dung của một dòng nhật ký. Lưu bản chụp của các tên tại lúc đó chứ không chỉ lưu id, để dòng cũ vẫn
/// đọc được sau khi card bị xóa hay đổi tên.
/// </summary>
/// <param name="Type">
/// Nằm trong DB và giao diện dựa vào nó, nên viết hẳn ra thay vì lấy theo tên class: đổi tên class không được
/// làm hỏng các dòng đã lưu. Cũng vì vậy, không đổi tên property của các record bên dưới.
/// </param>
public abstract record ActivityDetails([property: JsonIgnore] string Type);

public sealed record BoardCreated(string Name) : ActivityDetails("boardCreated");
public sealed record BoardRenamed(string From, string To) : ActivityDetails("boardRenamed");

public sealed record ListCreated(string List) : ActivityDetails("listCreated");
public sealed record ListRenamed(string From, string To) : ActivityDetails("listRenamed");
public sealed record ListDeleted(string List) : ActivityDetails("listDeleted");

public sealed record CardCreated(Guid CardId, string Card, string List) : ActivityDetails("cardCreated");

/// <param name="Card">Tiêu đề trước khi sửa.</param>
/// <param name="NewTitle"><c>null</c> nếu tiêu đề không đổi.</param>
/// <param name="DueDate">Hạn mới, <c>null</c> là bỏ hạn. Chỉ có nghĩa khi <paramref name="DueDateChanged"/>.</param>
public sealed record CardUpdated(
    Guid CardId, string Card, string? NewTitle, bool DescriptionChanged, bool DueDateChanged, DateOnly? DueDate)
    : ActivityDetails("cardUpdated");

public sealed record CardMoved(Guid CardId, string Card, string From, string To) : ActivityDetails("cardMoved");
public sealed record CardDeleted(Guid CardId, string Card) : ActivityDetails("cardDeleted");
public sealed record CardAssigned(Guid CardId, string Card, string Member) : ActivityDetails("cardAssigned");
public sealed record CardUnassigned(Guid CardId, string Card, string Member) : ActivityDetails("cardUnassigned");
public sealed record CardLabelAdded(Guid CardId, string Card, string Label) : ActivityDetails("cardLabelAdded");
public sealed record CardLabelRemoved(Guid CardId, string Card, string Label) : ActivityDetails("cardLabelRemoved");

public sealed record LabelCreated(string Label) : ActivityDetails("labelCreated");

/// <summary>Đổi tên hoặc đổi màu. Chỉ đổi màu thì hai tên giống nhau.</summary>
public sealed record LabelUpdated(string From, string To) : ActivityDetails("labelUpdated");
public sealed record LabelDeleted(string Label) : ActivityDetails("labelDeleted");

public sealed record MemberAdded(string Member, BoardRole Role) : ActivityDetails("memberAdded");
public sealed record MemberJoined() : ActivityDetails("memberJoined");
public sealed record MemberRoleChanged(string Member, BoardRole Role) : ActivityDetails("memberRoleChanged");
public sealed record MemberRemoved(string Member) : ActivityDetails("memberRemoved");

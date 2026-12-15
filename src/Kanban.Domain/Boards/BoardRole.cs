namespace Kanban.Domain.Boards;

/// <summary>Xếp theo quyền tăng dần, nên so sánh được bằng <c>&gt;=</c>.</summary>
public enum BoardRole
{
    Viewer = 1,
    Editor = 2,
    Owner = 3
}

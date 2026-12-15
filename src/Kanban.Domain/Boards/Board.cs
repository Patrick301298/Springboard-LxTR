namespace Kanban.Domain.Boards;

public sealed class Board
{
    public const int NameMaxLength = 100;

    private readonly List<BoardMember> _members = [];

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public IReadOnlyCollection<BoardMember> Members => _members;

    private Board(Guid id, string name, DateTimeOffset createdAt)
    {
        Id = id;
        Name = name;
        CreatedAt = createdAt;
    }

    /// <summary>Người tạo luôn là owner, nên không thể có board vô chủ.</summary>
    public static Board Create(string name, Guid ownerId, DateTimeOffset createdAt)
    {
        var board = new Board(Guid.CreateVersion7(createdAt), NormalizeName(name), createdAt);
        board._members.Add(new BoardMember(board.Id, ownerId, BoardRole.Owner, createdAt));
        return board;
    }

    public static string NormalizeName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Trim();
    }
}

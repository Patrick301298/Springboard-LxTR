using Kanban.Domain.Boards;

namespace Kanban.Application.Invites;

/// <summary>Những gì người cầm link được thấy trước khi tham gia.</summary>
/// <param name="JoinedBoardId">Chỉ có khi người xem đã là thành viên, để vào thẳng board.</param>
public sealed record InvitePreviewDto(string BoardName, string OwnerName, BoardRole Role, Guid? JoinedBoardId);

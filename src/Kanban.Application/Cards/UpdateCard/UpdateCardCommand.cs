using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Cards.UpdateCard;

/// <summary>Thay toàn bộ nội dung card: <c>Description</c> hay <c>DueDate</c> là <c>null</c> nghĩa là xóa.</summary>
/// <param name="Version">Version của card lúc người dùng bắt đầu sửa.</param>
public sealed record UpdateCardCommand(
    Guid BoardId, Guid CardId, string Title, string? Description, DateOnly? DueDate, int Version)
    : IRequest, IBoardRequest
{
    public BoardRole RequiredRole => BoardRole.Editor;
}

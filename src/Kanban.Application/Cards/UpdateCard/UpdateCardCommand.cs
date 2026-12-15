using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Cards.UpdateCard;

/// <summary>Thay toàn bộ nội dung card: <c>Description</c> là <c>null</c> nghĩa là xóa mô tả.</summary>
public sealed record UpdateCardCommand(Guid BoardId, Guid CardId, string Title, string? Description)
    : IRequest, IBoardRequest
{
    public BoardRole RequiredRole => BoardRole.Editor;
}

using Kanban.Application.Boards;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Cards.CreateCard;

public sealed record CreateCardCommand(Guid BoardId, Guid ListId, string Title, string? Description, DateOnly? DueDate)
    : IRequest<CardDto>, IBoardCommand
{
    public BoardRole RequiredRole => BoardRole.Editor;
}

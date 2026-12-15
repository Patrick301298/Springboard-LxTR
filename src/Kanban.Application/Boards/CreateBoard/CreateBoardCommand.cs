using MediatR;

namespace Kanban.Application.Boards.CreateBoard;

public sealed record CreateBoardCommand(string Name) : IRequest<BoardDto>;

using MediatR;

namespace Kanban.Application.Boards.ListBoards;

/// <summary>Các board mà người gọi là thành viên, mới nhất trước.</summary>
public sealed record ListBoardsQuery : IRequest<IReadOnlyList<BoardDto>>;

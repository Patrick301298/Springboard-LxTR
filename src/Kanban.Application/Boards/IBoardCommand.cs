using Kanban.Application.Common.Interfaces;

namespace Kanban.Application.Boards;

/// <summary>
/// Command làm thay đổi thứ mà người khác đang xem trên board.
/// <see cref="BoardChangedBehavior{TRequest,TResponse}"/> sẽ báo cho họ sau khi command thành công.
/// Handler phải tự ghi nhật ký qua <see cref="IActivityRepository"/>.
/// </summary>
public interface IBoardCommand : IBoardRequest, ITransactionalCommand;

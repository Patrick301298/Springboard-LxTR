using Kanban.Application.Common.Exceptions;

namespace Kanban.Application.Boards;

internal static class BoardErrors
{
    public static NotFoundException NotFound() => new("Không tìm thấy board.");
}

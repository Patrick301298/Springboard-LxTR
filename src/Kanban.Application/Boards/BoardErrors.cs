using Kanban.Application.Common.Exceptions;

namespace Kanban.Application.Boards;

internal static class BoardErrors
{
    public static NotFoundException NotFound() => new("Không tìm thấy board.");

    public static NotFoundException ListNotFound() => new("Không tìm thấy list trong board này.");

    public static NotFoundException CardNotFound() => new("Không tìm thấy card trong board này.");

    public static NotFoundException LabelNotFound() => new("Không tìm thấy label trong board này.");

    public static NotFoundException MemberNotFound() => new("Người này không phải thành viên của board.");
}

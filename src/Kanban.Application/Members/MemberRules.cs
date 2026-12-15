using FluentValidation;
using Kanban.Application.Boards;
using Kanban.Application.Common.Exceptions;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;

namespace Kanban.Application.Members;

/// <summary>Mỗi board có đúng một owner là người tạo, nên không ai được cấp hay mất role owner.</summary>
internal static class MemberRules
{
    public static IRuleBuilderOptions<T, BoardRole> AssignableRole<T>(this IRuleBuilder<T, BoardRole> rule) =>
        rule.Must(role => role is BoardRole.Editor or BoardRole.Viewer)
            .WithMessage("Role phải là editor hoặc viewer.");

    /// <summary>Tìm lý do không đổi hoặc xóa được một thành viên.</summary>
    public static async Task<Exception> ExplainFailureAsync(
        this IBoardRepository boards, Guid boardId, Guid userId, CancellationToken cancellationToken) =>
        await boards.GetRoleAsync(boardId, userId, cancellationToken) is null
            ? BoardErrors.MemberNotFound()
            : new ConflictException("Không thể đổi role hoặc xóa chủ board.");
}

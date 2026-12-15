using Kanban.Application.Common.Exceptions;

namespace Kanban.Application.Invites;

internal static class InviteErrors
{
    // Không phân biệt sai mã, hết hạn hay đã bị tắt: người cầm link không cần biết.
    public static NotFoundException NotUsable() => new("Link mời không đúng hoặc đã hết hạn.");
}

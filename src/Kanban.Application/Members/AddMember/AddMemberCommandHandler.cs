using FluentValidation;
using FluentValidation.Results;
using Kanban.Application.Activities;
using Kanban.Application.Common.Exceptions;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using Kanban.Domain.Users;
using MediatR;

namespace Kanban.Application.Members.AddMember;

public sealed class AddMemberCommandHandler(
    IUserRepository users,
    IMemberRepository members,
    IActivityRepository activities,
    TimeProvider timeProvider) : IRequestHandler<AddMemberCommand, MemberDto>
{
    public async Task<MemberDto> Handle(AddMemberCommand request, CancellationToken cancellationToken)
    {
        // Báo lỗi ở field Email thay vì 404, vì 404 trên route này nghĩa là không tìm thấy board.
        var user = await users.FindByEmailAsync(User.NormalizeEmail(request.Email), cancellationToken)
            ?? throw new ValidationException(
                [new ValidationFailure(nameof(request.Email), "Chưa có tài khoản nào dùng email này.")]);

        var member = new BoardMember(request.BoardId, user.Id, request.Role, timeProvider.GetUtcNow());
        if (!await members.TryAddAsync(member, cancellationToken))
        {
            throw new ConflictException("Người này đã là thành viên của board.");
        }

        await activities.AddAsync(
            request.BoardId, new MemberAdded(user.DisplayName, member.Role), cancellationToken);

        return new MemberDto(user.Id, user.Email, user.DisplayName, member.Role);
    }
}

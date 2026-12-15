using System.Buffers.Text;
using System.Security.Cryptography;
using Kanban.Application.Common.Interfaces;
using Kanban.Domain.Boards;
using MediatR;

namespace Kanban.Application.Invites.CreateInvite;

public sealed class CreateInviteCommandHandler(IInviteRepository invites, TimeProvider timeProvider)
    : IRequestHandler<CreateInviteCommand, InviteDto>
{
    // 192 bit ngẫu nhiên, không thể đoán mò. Không dùng Guid v7 vì phần đầu là thời gian.
    private const int TokenBytes = 24;

    public async Task<InviteDto> Handle(CreateInviteCommand request, CancellationToken cancellationToken)
    {
        var token = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(TokenBytes));
        var expiresAt = timeProvider.GetUtcNow() + BoardInvite.Lifetime;

        await invites.SaveAsync(new BoardInvite(request.BoardId, token, request.Role, expiresAt), cancellationToken);
        return new InviteDto(token, request.Role, expiresAt);
    }
}

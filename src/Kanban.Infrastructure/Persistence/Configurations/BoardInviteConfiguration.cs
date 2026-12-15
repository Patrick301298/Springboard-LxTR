using Kanban.Domain.Boards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kanban.Infrastructure.Persistence.Configurations;

internal sealed class BoardInviteConfiguration : IEntityTypeConfiguration<BoardInvite>
{
    public void Configure(EntityTypeBuilder<BoardInvite> builder)
    {
        // Khóa chính là board_id, nên DB bảo đảm mỗi board chỉ có một link.
        builder.HasKey(x => x.BoardId);
        builder.Property(x => x.Token).HasMaxLength(BoardInvite.TokenMaxLength);
        builder.HasIndex(x => x.Token).IsUnique();
        // Lưu giống role của BoardMember, để chép thẳng sang được.
        builder.Property(x => x.Role)
            .HasConversion(role => role.ToString().ToLowerInvariant(), value => Enum.Parse<BoardRole>(value, true))
            .HasMaxLength(20);
        builder.HasOne<Board>().WithOne().HasForeignKey<BoardInvite>(x => x.BoardId).OnDelete(DeleteBehavior.Cascade);
    }
}

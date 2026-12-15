using Kanban.Domain.Boards;
using Kanban.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kanban.Infrastructure.Persistence.Configurations;

internal sealed class BoardMemberConfiguration : IEntityTypeConfiguration<BoardMember>
{
    public const string PrimaryKeyName = "pk_board_members";

    public void Configure(EntityTypeBuilder<BoardMember> builder)
    {
        // Khóa chính (board_id, user_id) phục vụ luôn việc tra quyền.
        // EF tự thêm index user_id từ khóa ngoại, dùng cho danh sách board của một user.
        builder.HasKey(x => new { x.BoardId, x.UserId }).HasName(PrimaryKeyName);

        // Lưu "owner"/"editor"/"viewer" để đọc thẳng trong DB được.
        builder.Property(x => x.Role)
            .HasConversion(role => role.ToString().ToLowerInvariant(), value => Enum.Parse<BoardRole>(value, true))
            .HasMaxLength(20);

        builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

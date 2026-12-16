using Kanban.Domain.Boards;
using Kanban.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kanban.Infrastructure.Persistence.Configurations;

internal sealed class ActivityConfiguration : IEntityTypeConfiguration<Activity>
{
    public void Configure(EntityTypeBuilder<Activity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseSerialColumn();
        builder.Property(x => x.Type).HasMaxLength(Activity.TypeMaxLength);
        builder.Property(x => x.Payload).HasColumnType("jsonb");

        // Khớp với câu đọc nhật ký: một board, mới nhất trước.
        builder.HasIndex(x => new { x.BoardId, x.Id }).IsDescending(false, true);

        builder.HasOne<Board>().WithMany().HasForeignKey(x => x.BoardId).OnDelete(DeleteBehavior.Cascade);
        // Không cascade: xóa một user không được lặng lẽ xóa luôn lịch sử của các board.
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.ActorId).OnDelete(DeleteBehavior.Restrict);
    }
}

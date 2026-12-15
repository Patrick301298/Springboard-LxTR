using Kanban.Domain.Boards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kanban.Infrastructure.Persistence.Configurations;

internal sealed class LabelConfiguration : IEntityTypeConfiguration<Label>
{
    public void Configure(EntityTypeBuilder<Label> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Name).HasMaxLength(Label.NameMaxLength);
        // Lưu dạng chữ để đọc thẳng trong DB được, giống role của BoardMember.
        builder.Property(x => x.Color)
            .HasConversion(color => color.ToString().ToLowerInvariant(), value => Enum.Parse<LabelColor>(value, true))
            .HasMaxLength(20);
        builder.HasOne<Board>().WithMany().HasForeignKey(x => x.BoardId).OnDelete(DeleteBehavior.Cascade);
    }
}

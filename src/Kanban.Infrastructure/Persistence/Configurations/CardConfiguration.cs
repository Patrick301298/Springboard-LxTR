using Kanban.Domain.Boards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kanban.Infrastructure.Persistence.Configurations;

internal sealed class CardConfiguration : IEntityTypeConfiguration<Card>
{
    public void Configure(EntityTypeBuilder<Card> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Title).HasMaxLength(Card.TitleMaxLength);
        builder.Property(x => x.Description).HasMaxLength(Card.DescriptionMaxLength);
        // So sánh theo byte, khớp với cách sinh khóa của FractionalIndex.
        builder.Property(x => x.Position).UseCollation("C");
        builder.HasIndex(x => new { x.ListId, x.Position });
        builder.HasOne<BoardList>().WithMany().HasForeignKey(x => x.ListId).OnDelete(DeleteBehavior.Cascade);
    }
}

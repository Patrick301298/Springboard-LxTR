using Kanban.Domain.Boards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kanban.Infrastructure.Persistence.Configurations;

internal sealed class CardLabelConfiguration : IEntityTypeConfiguration<CardLabel>
{
    public const string CardForeignKeyName = "fk_card_labels_cards_card_id";

    public void Configure(EntityTypeBuilder<CardLabel> builder)
    {
        builder.HasKey(x => new { x.CardId, x.LabelId });
        builder.HasOne<Card>().WithMany()
            .HasForeignKey(x => x.CardId)
            .HasConstraintName(CardForeignKeyName)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Label>().WithMany().HasForeignKey(x => x.LabelId).OnDelete(DeleteBehavior.Cascade);
    }
}

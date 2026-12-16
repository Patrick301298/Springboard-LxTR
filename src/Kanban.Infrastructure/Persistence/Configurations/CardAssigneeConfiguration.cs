using Kanban.Domain.Boards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kanban.Infrastructure.Persistence.Configurations;

internal sealed class CardAssigneeConfiguration : IEntityTypeConfiguration<CardAssignee>
{
    public const string CardForeignKeyName = "fk_card_assignees_cards_card_id";

    public void Configure(EntityTypeBuilder<CardAssignee> builder)
    {
        builder.HasKey(x => new { x.CardId, x.UserId });
        builder.HasOne<Card>().WithMany()
            .HasForeignKey(x => x.CardId)
            .HasConstraintName(CardForeignKeyName)
            .OnDelete(DeleteBehavior.Cascade);
        // Trỏ tới board_members chứ không phải users: DB bảo đảm chỉ giao được cho thành viên, và xóa
        // thành viên thì tự gỡ họ khỏi mọi card của board.
        builder.HasOne<BoardMember>().WithMany()
            .HasForeignKey(x => new { x.BoardId, x.UserId })
            .OnDelete(DeleteBehavior.Cascade);
    }
}

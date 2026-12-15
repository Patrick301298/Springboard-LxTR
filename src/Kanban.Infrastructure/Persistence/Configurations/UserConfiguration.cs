using Kanban.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kanban.Infrastructure.Persistence.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public const string EmailIndexName = "ix_users_email";

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Email).HasMaxLength(User.EmailMaxLength);
        builder.Property(x => x.DisplayName).HasMaxLength(User.DisplayNameMaxLength);
        builder.HasIndex(x => x.Email).IsUnique().HasDatabaseName(EmailIndexName);
    }
}

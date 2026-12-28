
namespace MeCom.Database.Configurations;

public sealed class IdempotencyRecordConfiguration : IEntityTypeConfiguration<IdempotencyRecord>
{
    public void Configure(EntityTypeBuilder<IdempotencyRecord> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Key).HasMaxLength(128).IsRequired();
        builder.Property(r => r.HttpMethod).HasMaxLength(16).IsRequired();
        builder.Property(r => r.RequestPath).HasMaxLength(256).IsRequired();
        builder.HasIndex(r => new { r.Key, r.UserId }).IsUnique();
        builder.HasIndex(r => r.ExpiresAt);
    }
}

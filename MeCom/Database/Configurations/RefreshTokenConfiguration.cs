
namespace MeCom.Database.Configurations;

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.TokenHash)
            .IsRequired()
            .HasMaxLength(128);
        builder.Property(rt => rt.ExpiresAtUtc)
            .IsRequired();    
        builder.Property(rt => rt.CreatedAtUtc)
            .IsRequired();
        builder.HasIndex(rt => rt.TokenHash)
            .IsUnique();
        builder.HasIndex(rt => rt.UserId);
        builder.HasOne(rt => rt.User)
            .WithMany()
            .HasForeignKey(rt => rt.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
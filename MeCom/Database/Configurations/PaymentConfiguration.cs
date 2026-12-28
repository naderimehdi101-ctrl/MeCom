
namespace MeCom.Database.Configurations;

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Currency)
            .HasMaxLength(3)
            .IsRequired();
        builder.Property(x => x.Status)
            .HasConversion<string>();
        builder.Property(x => x.ProviderReference)
            .HasMaxLength(128);
        builder.HasOne<Order>()
            .WithMany()
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.OrderId)
        .IsUnique();      
    }
}
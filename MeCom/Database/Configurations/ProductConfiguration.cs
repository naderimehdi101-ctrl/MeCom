
namespace MeCom.Database.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired();
        builder.Property(x => x.Sku)
            .HasMaxLength(40)
            .IsRequired();    
        builder.Property(x => x.Currency)
            .HasMaxLength(3)
            .IsRequired();
        builder.HasIndex(x => x.Sku)
            .IsUnique();
    }
}
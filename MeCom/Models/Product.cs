namespace MeCom.Models;

public sealed class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public long PriceCents { get; set; }
    public string Currency { get; set; } = "EUR";
    public int StockQuantity { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    [ConcurrencyCheck] public long Version { get; set; } = 1;
}

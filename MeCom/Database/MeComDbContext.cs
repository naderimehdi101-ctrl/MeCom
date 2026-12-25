namespace MeCom.Database;

public class MeComDbContext : DbContext
{
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Cart> Carts { get; set; } = null!;
    public DbSet<CartItem> CartItems { get; set; } = null!;
    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<OrderItem> OrderItems { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;

    public MeComDbContext(DbContextOptions<MeComDbContext> options) : base(options)
    {

    }
}

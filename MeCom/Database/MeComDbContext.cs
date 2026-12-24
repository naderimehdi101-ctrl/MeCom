namespace MeCom.Database;

public class MeComDbContext : DbContext
{
    public DbSet<Product> Products { get; set; } = null!;

    public MeComDbContext(DbContextOptions<MeComDbContext> options) : base(options)
    {

    }
}

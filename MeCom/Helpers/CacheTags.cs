namespace MeCom.Infrastructures;

public static class CachePolicies
{
    public const string Products = "ProductsPolicy";
    public const string Carts = "CartsPolicy";
    public const string Orders = "OrdersPolicy";
    public const string Payments = "PaymentsPolicy";
}

public static class CacheTags
{
    public const string Products = "products";
    public const string Carts = "carts";
    public const string Orders = "orders";
    public const string Payments = "payments";
}

public static class OutputCacheExtensions
{
    public static IServiceCollection AddMeComOutputCache(this IServiceCollection services)
    {
        services.AddOutputCache(options =>
        {
            options.AddPolicy(CachePolicies.Products, policy => policy
                .Expire(TimeSpan.FromMinutes(2))
                .SetVaryByQuery("lastId", "pageSize")
                .SetVaryByRouteValue("id")
                .Tag(CacheTags.Products));

            options.AddPolicy(CachePolicies.Carts, policy => policy
                .Expire(TimeSpan.FromSeconds(30))
                .SetVaryByRouteValue("userId")
                .Tag(CacheTags.Carts));

            options.AddPolicy(CachePolicies.Orders, policy => policy
                .Expire(TimeSpan.FromSeconds(30))
                .SetVaryByQuery("lastId", "pageSize")
                .SetVaryByRouteValue("orderId", "userId")
                .Tag(CacheTags.Orders));

            options.AddPolicy(CachePolicies.Payments, policy => policy
                .Expire(TimeSpan.FromSeconds(30))
                .SetVaryByRouteValue("orderId", "paymentId")
                .Tag(CacheTags.Payments));
        });

        return services;
    }
}

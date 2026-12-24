namespace MeCom.Features.Products.DeleteProduct;

public sealed class DeleteProductHandler(MeComDbContext db)
{
    public async Task<Result> HandleAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var deletedRows = await db.Products
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync(ct);

        if (deletedRows == 0)
            return Result.Fail(new NotFoundError("Product", id));

        return Result.Ok();
    }
}
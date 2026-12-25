using MeCom.Helpers;

namespace MeCom.Features.Orders.GetOrdersByUser;

public sealed record GetUserOrderSummaryResponse(
    int CursorId,
    Guid Id,
    DateTimeOffset CreatedAt,
    OrderStatus Status,
    int ItemCount,
    long TotalCents
);

public sealed class GetOrdersByUserHandler(MeComDbContext db)
{
    public async Task<Result<CursorPagedResponse<GetUserOrderSummaryResponse>>> HandleAsync(
        Guid userId,
        PaginationQuery pagination,
        CancellationToken ct = default)
    {
        if (userId == Guid.Empty)
            return Result.Fail<CursorPagedResponse<GetUserOrderSummaryResponse>>(
                new ValidationError("User id is required."));

        var orders = await db.Orders
            .AsNoTracking()
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ThenByDescending(o => o.Id)
            .Select(o => new
            {
                o.Id,
                o.CreatedAt,
                o.Status,
                ItemCount = o.Items.Sum(i => i.Quantity),
                o.TotalCents
            })
            .ToListAsync(ct);

        var projected = orders
            .Select((o, index) => new GetUserOrderSummaryResponse(
                CursorId: index + 1,
                Id: o.Id,
                CreatedAt: o.CreatedAt,
                Status: o.Status,
                ItemCount: o.ItemCount,
                TotalCents: o.TotalCents))
            .Where(x => pagination.LastId is null || x.CursorId > pagination.LastId)
            .AsQueryable();

        var page = await projected.ToCursorPageAsync(
            lastId: pagination.LastId,
            pageSize: pagination.PageSize,
            IdSelector: x => x.CursorId,
            ct: ct);

        return Result.Ok(page);
    }
}


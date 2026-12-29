namespace MeCom.Features.Orders.UpdateOrderStatus;

public sealed record UpdateOrderStatusRequest(OrderStatus Status);

public sealed record UpdateOrderStatusResponse(
    Guid Id,
    OrderStatus Status
);

public sealed class UpdateOrderStatusHandler(MeComDbContext db)
{
    public async Task<Result<UpdateOrderStatusResponse>> HandleAsync(
        Guid orderId,
        UpdateOrderStatusRequest request,
        CancellationToken ct = default)
    {
        var order = await db.Orders
            .FirstOrDefaultAsync(o => o.Id == orderId, ct);

        if (order is null)
            return Result.Fail<UpdateOrderStatusResponse>(new NotFoundError("Order", orderId));

        if (order.Status == OrderStatus.Cancelled)
            return Result.Fail<UpdateOrderStatusResponse>(
                new ConflictError("Cannot update a cancelled order."));

        if (order.Status == OrderStatus.Delivered && request.Status != OrderStatus.Delivered)
            return Result.Fail<UpdateOrderStatusResponse>(
                new ConflictError("Cannot change the status of a delivered order."));

        order.Status = request.Status;
        await db.SaveChangesAsync(ct);

        return Result.Ok(new UpdateOrderStatusResponse(order.Id, order.Status));
    }
}

public sealed class UpdateOrderStatusValidator : AbstractValidator<UpdateOrderStatusRequest>
{
    public UpdateOrderStatusValidator()
    {
        RuleFor(x => x.Status).ValidOrderStatus();
    }
}
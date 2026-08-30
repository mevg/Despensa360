namespace Despensa360.Api.Features.Inventory;

public static class CreateInventoryEndpoint
{
    public static async Task<IResult> Handle(
        [FromBody] CreateInventoryItemCommand request,
        ICommandHandler<CreateInventoryItemCommand, InventoryId> handler,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(handler);
        var id = await handler.Handle(request, cancellationToken).ConfigureAwait(false);
        return Results.Created($"/inventory/{id}", id.Value);
    }
}
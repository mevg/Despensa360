using SharpGrip.FluentValidation.AutoValidation.Endpoints.Extensions;

namespace Despensa360.Api.Features.Inventory;

public static class InventoryEndpoints
{
    public static IEndpointRouteBuilder MapInventoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/inventory");

        group
            .MapPost("/", CreateInventoryEndpoint.Handle)
            .AddFluentValidationAutoValidation();

        return app;
    }
}
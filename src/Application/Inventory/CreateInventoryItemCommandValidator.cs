namespace Despensa360.Application.Inventory;

public sealed class CreateInventoryItemCommandValidator : AbstractValidator<CreateInventoryItemCommand>
{
    public CreateInventoryItemCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty()
            .WithMessage("Product Id is required.")
            .Must(id => Guid.TryParse(id, out _))
            .WithMessage("Product Id must be a valid GUID.");


        RuleFor(x => x.LocationId)
            .NotEmpty()
            .WithMessage("Location Id is required.")
            .Must(id => Guid.TryParse(id, out _))
            .WithMessage("Location Id must be a valid GUID.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than 0.");

        RuleFor(x => x.UnitId)
            .NotEmpty()
            .WithMessage("Unit Id is required.")
            .Must(id => Guid.TryParse(id, out _))
            .WithMessage("Unit Id must be a valid GUID.");

        RuleFor(x => x.MinimumQuantity)
            .GreaterThanOrEqualTo(0)
            .WithMessage("MinimumQuantity must be greater than or equal to 0.");

        RuleFor(x => x.Notes)
            .MaximumLength(500)
            .WithMessage("Notes must not exceed 500 characters.")
            .When(x => x.Notes is not null);
    }
}
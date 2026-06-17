namespace Despensa360.Domain.Common;

public record AppError(string Code, string Name)
{
    public static readonly AppError None = new("", "");
    public static readonly AppError NullValue = new("Error.NullValue", "Null value was provides.");
}
using WarehouseSearchSystem.Domain;

namespace WarehouseSearchSystem.Controller;

/// <summary>Outcome of executing one user command.</summary>
public sealed record CommandResult(
    bool IsExit,
    bool IsError,
    string Message,
    IReadOnlyList<Product>? Products = null)
{
    public static CommandResult Info(string message) => new(false, false, message);

    public static CommandResult Error(string message) => new(false, true, message);

    public static CommandResult Exit(string message) => new(true, false, message);

    public static CommandResult WithProducts(IReadOnlyList<Product> products, string message) =>
        new(false, false, message, products);
}

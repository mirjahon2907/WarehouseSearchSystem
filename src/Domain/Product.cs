namespace WarehouseSearchSystem.Domain;

/// <summary>A product stored in the tableware and household goods warehouse.</summary>
public class Product
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Category { get; init; } = string.Empty;

    public decimal Price { get; init; }

    public int Quantity { get; init; }
}

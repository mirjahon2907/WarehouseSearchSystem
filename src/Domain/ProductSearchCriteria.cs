namespace WarehouseSearchSystem.Domain;

/// <summary>Combination of parameters used to search for products. Every set parameter must match.</summary>
public class ProductSearchCriteria
{
    public int? Id { get; set; }

    public string? Name { get; set; }

    public string? Category { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public bool IsEmpty =>
        Id is null
        && string.IsNullOrWhiteSpace(Name)
        && string.IsNullOrWhiteSpace(Category)
        && MinPrice is null
        && MaxPrice is null;
}

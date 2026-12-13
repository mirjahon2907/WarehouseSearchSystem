namespace WarehouseSearchSystem.Domain;

/// <summary>Provides access to the stored inventory.</summary>
public interface IProductRepository
{
    IReadOnlyList<Product> GetAll();
}

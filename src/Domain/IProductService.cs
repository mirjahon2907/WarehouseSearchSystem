namespace WarehouseSearchSystem.Domain;

/// <summary>Business operations over the inventory.</summary>
public interface IProductService
{
    IReadOnlyList<Product> Search(ProductSearchCriteria criteria);

    IReadOnlyList<Product> GetAllSorted(SortField sortField, bool descending = false);
}

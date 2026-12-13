using WarehouseSearchSystem.Domain;

namespace WarehouseSearchSystem.Tests.Fakes;

internal sealed class FakeProductService : IProductService
{
    public List<Product> Result { get; } = new();

    public Exception? ExceptionToThrow { get; set; }

    public ProductSearchCriteria? LastCriteria { get; private set; }

    public SortField? LastSortField { get; private set; }

    public bool LastDescending { get; private set; }

    public int SearchCalls { get; private set; }

    public int SortCalls { get; private set; }

    public IReadOnlyList<Product> Search(ProductSearchCriteria criteria)
    {
        SearchCalls++;
        LastCriteria = criteria;

        if (ExceptionToThrow is not null)
        {
            throw ExceptionToThrow;
        }

        return Result;
    }

    public IReadOnlyList<Product> GetAllSorted(SortField sortField, bool descending = false)
    {
        SortCalls++;
        LastSortField = sortField;
        LastDescending = descending;

        if (ExceptionToThrow is not null)
        {
            throw ExceptionToThrow;
        }

        return Result;
    }
}

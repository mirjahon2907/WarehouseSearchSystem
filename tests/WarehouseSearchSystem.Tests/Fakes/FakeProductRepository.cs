using WarehouseSearchSystem.Domain;

namespace WarehouseSearchSystem.Tests.Fakes;

internal sealed class FakeProductRepository : IProductRepository
{
    private readonly List<Product> _products;

    public FakeProductRepository(params Product[] products)
    {
        _products = products.ToList();
    }

    public IReadOnlyList<Product> GetAll() => _products;
}

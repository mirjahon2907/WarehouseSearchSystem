using WarehouseSearchSystem.Domain;

namespace WarehouseSearchSystem.Service;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public IReadOnlyList<Product> Search(ProductSearchCriteria criteria)
    {
        if (criteria is null)
        {
            throw new ArgumentNullException(nameof(criteria));
        }

        if (criteria.MinPrice > criteria.MaxPrice)
        {
            throw new ArgumentException("Minimum price cannot be greater than maximum price.", nameof(criteria));
        }

        IEnumerable<Product> query = _repository.GetAll();

        if (criteria.Id.HasValue)
        {
            query = query.Where(p => p.Id == criteria.Id.Value);
        }

        if (!string.IsNullOrWhiteSpace(criteria.Name))
        {
            string name = criteria.Name.Trim();
            query = query.Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Category))
        {
            string category = criteria.Category.Trim();
            query = query.Where(p => p.Category.Contains(category, StringComparison.OrdinalIgnoreCase));
        }

        if (criteria.MinPrice.HasValue)
        {
            query = query.Where(p => p.Price >= criteria.MinPrice.Value);
        }

        if (criteria.MaxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= criteria.MaxPrice.Value);
        }

        return query.ToList();
    }

    public IReadOnlyList<Product> GetAllSorted(SortField sortField, bool descending = false)
    {
        IReadOnlyList<Product> products = _repository.GetAll();

        IOrderedEnumerable<Product> ordered = sortField switch
        {
            SortField.Id => Order(products, p => p.Id, descending, null),
            SortField.Name => Order(products, p => p.Name, descending, StringComparer.OrdinalIgnoreCase),
            SortField.Category => Order(products, p => p.Category, descending, StringComparer.OrdinalIgnoreCase),
            SortField.Price => Order(products, p => p.Price, descending, null),
            SortField.Quantity => Order(products, p => p.Quantity, descending, null),
            _ => throw new ArgumentOutOfRangeException(nameof(sortField), sortField, "Unknown sort field."),
        };

        return ordered.ThenBy(p => p.Id).ToList();
    }

    private static IOrderedEnumerable<Product> Order<TKey>(
        IEnumerable<Product> products,
        Func<Product, TKey> keySelector,
        bool descending,
        IComparer<TKey>? comparer)
    {
        return descending
            ? products.OrderByDescending(keySelector, comparer)
            : products.OrderBy(keySelector, comparer);
    }
}

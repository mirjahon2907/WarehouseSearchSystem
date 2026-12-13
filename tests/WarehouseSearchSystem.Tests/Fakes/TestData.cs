using WarehouseSearchSystem.Domain;

namespace WarehouseSearchSystem.Tests.Fakes;

internal static class TestData
{
    public static Product[] SampleProducts() => new[]
    {
        new Product { Id = 1, Name = "Porcelain Dinner Plate", Category = "Plates", Price = 8.50m, Quantity = 120 },
        new Product { Id = 2, Name = "Glass Tea Cup", Category = "Cups", Price = 3.75m, Quantity = 150 },
        new Product { Id = 3, Name = "Ceramic Coffee Mug", Category = "Cups", Price = 4.99m, Quantity = 200 },
        new Product { Id = 4, Name = "Cast Iron Skillet", Category = "Cookware", Price = 39.90m, Quantity = 18 },
        new Product { Id = 5, Name = "Glass Soup Bowl", Category = "Bowls", Price = 5.25m, Quantity = 75 },
    };

    public static int[] Ids(IEnumerable<Product> products) => products.Select(p => p.Id).ToArray();
}

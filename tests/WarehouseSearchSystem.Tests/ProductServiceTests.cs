using WarehouseSearchSystem.Domain;
using WarehouseSearchSystem.Service;
using WarehouseSearchSystem.Tests.Fakes;
using Xunit;

namespace WarehouseSearchSystem.Tests;

public class ProductServiceTests
{
    private static ProductService CreateService() =>
        new(new FakeProductRepository(TestData.SampleProducts()));

    [Fact]
    public void Constructor_NullRepository_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new ProductService(null!));
    }

    [Fact]
    public void Search_NullCriteria_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => CreateService().Search(null!));
    }

    [Fact]
    public void Search_EmptyCriteria_ReturnsAllProducts()
    {
        var result = CreateService().Search(new ProductSearchCriteria());

        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, TestData.Ids(result));
    }

    [Fact]
    public void Search_ByNamePart_IgnoresCase()
    {
        var result = CreateService().Search(new ProductSearchCriteria { Name = "GLASS" });

        Assert.Equal(new[] { 2, 5 }, TestData.Ids(result));
    }

    [Fact]
    public void Search_ById_ReturnsSingleProduct()
    {
        var result = CreateService().Search(new ProductSearchCriteria { Id = 3 });

        Assert.Equal(new[] { 3 }, TestData.Ids(result));
    }

    [Fact]
    public void Search_ByCategory_IgnoresCase()
    {
        var result = CreateService().Search(new ProductSearchCriteria { Category = "cups" });

        Assert.Equal(new[] { 2, 3 }, TestData.Ids(result));
    }

    [Fact]
    public void Search_ByPriceRange_IncludesBoundariesAndExcludesOutside()
    {
        var result = CreateService().Search(new ProductSearchCriteria { MinPrice = 4m, MaxPrice = 8.50m });

        Assert.Equal(new[] { 1, 3, 5 }, TestData.Ids(result));
    }

    [Fact]
    public void Search_ByMinPriceOnly_ReturnsExpensiveProducts()
    {
        var result = CreateService().Search(new ProductSearchCriteria { MinPrice = 8m });

        Assert.Equal(new[] { 1, 4 }, TestData.Ids(result));
    }

    [Fact]
    public void Search_ByMaxPriceOnly_ReturnsCheapProducts()
    {
        var result = CreateService().Search(new ProductSearchCriteria { MaxPrice = 4m });

        Assert.Equal(new[] { 2 }, TestData.Ids(result));
    }

    [Fact]
    public void Search_CombinedCriteria_AllMustMatch()
    {
        var result = CreateService().Search(new ProductSearchCriteria { Name = "glass", MaxPrice = 5m });

        Assert.Equal(new[] { 2 }, TestData.Ids(result));
    }

    [Fact]
    public void Search_NoMatches_ReturnsEmptyList()
    {
        var result = CreateService().Search(new ProductSearchCriteria { Name = "does not exist" });

        Assert.Empty(result);
    }

    [Fact]
    public void Search_MinPriceGreaterThanMaxPrice_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => CreateService().Search(new ProductSearchCriteria { MinPrice = 10m, MaxPrice = 5m }));
    }

    [Fact]
    public void GetAllSorted_ById_ReturnsAscendingIds()
    {
        var result = CreateService().GetAllSorted(SortField.Id);

        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, TestData.Ids(result));
    }

    [Fact]
    public void GetAllSorted_ByNameAscending_OrdersAlphabetically()
    {
        var result = CreateService().GetAllSorted(SortField.Name);

        Assert.Equal(new[] { 4, 3, 5, 2, 1 }, TestData.Ids(result));
    }

    [Fact]
    public void GetAllSorted_ByPriceDescending_OrdersFromMostExpensive()
    {
        var result = CreateService().GetAllSorted(SortField.Price, descending: true);

        Assert.Equal(new[] { 4, 1, 5, 3, 2 }, TestData.Ids(result));
    }

    [Fact]
    public void GetAllSorted_ByQuantityAscending_OrdersFromSmallestStock()
    {
        var result = CreateService().GetAllSorted(SortField.Quantity);

        Assert.Equal(new[] { 4, 5, 1, 2, 3 }, TestData.Ids(result));
    }

    [Fact]
    public void GetAllSorted_ByCategory_UsesIdForTies()
    {
        var result = CreateService().GetAllSorted(SortField.Category);

        Assert.Equal(new[] { 5, 4, 2, 3, 1 }, TestData.Ids(result));
    }

    [Fact]
    public void GetAllSorted_UnknownField_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateService().GetAllSorted((SortField)99));
    }

    [Fact]
    public void GetAllSorted_EmptyRepository_ReturnsEmptyList()
    {
        var service = new ProductService(new FakeProductRepository());

        Assert.Empty(service.GetAllSorted(SortField.Name));
    }
}

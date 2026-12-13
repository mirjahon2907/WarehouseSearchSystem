using WarehouseSearchSystem.Controller;
using WarehouseSearchSystem.Domain;
using WarehouseSearchSystem.Tests.Fakes;
using Xunit;

namespace WarehouseSearchSystem.Tests;

public class CommandControllerTests
{
    private readonly FakeProductService _service = new();
    private readonly CommandController _controller;

    public CommandControllerTests()
    {
        _controller = new CommandController(_service);
    }

    [Fact]
    public void Constructor_NullService_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new CommandController(null!));
    }

    [Fact]
    public void Execute_EmptyInput_ReturnsError()
    {
        CommandResult result = _controller.Execute("   ");

        Assert.True(result.IsError);
    }

    [Fact]
    public void Execute_UnknownCommand_ReturnsError()
    {
        CommandResult result = _controller.Execute("dance");

        Assert.True(result.IsError);
        Assert.Contains("dance", result.Message);
    }

    [Fact]
    public void Execute_Help_ListsCommands()
    {
        CommandResult result = _controller.Execute("help");

        Assert.False(result.IsError);
        Assert.Contains("search", result.Message);
    }

    [Fact]
    public void Execute_Exit_RequestsExit()
    {
        CommandResult result = _controller.Execute("exit");

        Assert.True(result.IsExit);
    }

    [Fact]
    public void Execute_CommandNameIsCaseInsensitive()
    {
        CommandResult result = _controller.Execute("EXIT");

        Assert.True(result.IsExit);
    }

    [Fact]
    public void Execute_List_SortsByIdAscendingByDefault()
    {
        _service.Result.AddRange(TestData.SampleProducts());

        _controller.Execute("list");

        Assert.Equal(SortField.Id, _service.LastSortField);
        Assert.False(_service.LastDescending);
    }

    [Fact]
    public void Execute_ListPriceDesc_PassesFieldAndDirection()
    {
        _service.Result.AddRange(TestData.SampleProducts());

        _controller.Execute("list price desc");

        Assert.Equal(SortField.Price, _service.LastSortField);
        Assert.True(_service.LastDescending);
    }

    [Fact]
    public void Execute_ListReturnsProductsFromService()
    {
        _service.Result.AddRange(TestData.SampleProducts());

        CommandResult result = _controller.Execute("list name");

        Assert.Equal(5, result.Products!.Count);
    }

    [Fact]
    public void Execute_ListUnknownOption_ReturnsErrorWithoutCallingService()
    {
        CommandResult result = _controller.Execute("list weight");

        Assert.True(result.IsError);
        Assert.Equal(0, _service.SortCalls);
    }

    [Fact]
    public void Execute_ListWithEmptyInventory_SaysInventoryIsEmpty()
    {
        CommandResult result = _controller.Execute("list");

        Assert.Contains("empty", result.Message);
    }

    [Fact]
    public void Execute_SearchWithPlainText_SearchesByName()
    {
        _controller.Execute("search glass cup");

        Assert.Equal("glass cup", _service.LastCriteria!.Name);
    }

    [Fact]
    public void Execute_SearchWithKeyValues_FillsEveryCriterion()
    {
        _controller.Execute("search id=5 name=\"dinner plate\" category=Plates min=1.5 max=20");

        ProductSearchCriteria criteria = _service.LastCriteria!;

        Assert.Equal(5, criteria.Id);
        Assert.Equal("dinner plate", criteria.Name);
        Assert.Equal("Plates", criteria.Category);
        Assert.Equal(1.5m, criteria.MinPrice);
        Assert.Equal(20m, criteria.MaxPrice);
    }

    [Fact]
    public void Execute_SearchWithoutArguments_ReturnsError()
    {
        CommandResult result = _controller.Execute("search");

        Assert.True(result.IsError);
        Assert.Equal(0, _service.SearchCalls);
    }

    [Fact]
    public void Execute_SearchWithEmptyValue_ReturnsError()
    {
        CommandResult result = _controller.Execute("search name=\"\"");

        Assert.True(result.IsError);
        Assert.Equal(0, _service.SearchCalls);
    }

    [Fact]
    public void Execute_SearchWithInvalidId_ReturnsError()
    {
        CommandResult result = _controller.Execute("search id=abc");

        Assert.True(result.IsError);
        Assert.Contains("abc", result.Message);
    }

    [Fact]
    public void Execute_SearchWithInvalidMinPrice_ReturnsError()
    {
        CommandResult result = _controller.Execute("search min=cheap");

        Assert.True(result.IsError);
    }

    [Fact]
    public void Execute_SearchWithInvalidMaxPrice_ReturnsError()
    {
        CommandResult result = _controller.Execute("search max=expensive");

        Assert.True(result.IsError);
    }

    [Fact]
    public void Execute_SearchWithUnknownKey_ReturnsError()
    {
        CommandResult result = _controller.Execute("search color=red");

        Assert.True(result.IsError);
        Assert.Contains("color", result.Message);
    }

    [Fact]
    public void Execute_SearchWithLeftoverText_ReturnsError()
    {
        CommandResult result = _controller.Execute("search name=cup extra");

        Assert.True(result.IsError);
        Assert.Contains("extra", result.Message);
    }

    [Fact]
    public void Execute_SearchWithMinGreaterThanMax_ReturnsErrorWithoutCallingService()
    {
        CommandResult result = _controller.Execute("search min=20 max=5");

        Assert.True(result.IsError);
        Assert.Equal(0, _service.SearchCalls);
    }

    [Fact]
    public void Execute_SearchWithoutMatches_ReportsNoProductsFound()
    {
        CommandResult result = _controller.Execute("search teapot");

        Assert.False(result.IsError);
        Assert.Equal("No products found.", result.Message);
        Assert.Empty(result.Products!);
    }

    [Fact]
    public void Execute_SearchWithMatches_ReportsCount()
    {
        _service.Result.AddRange(TestData.SampleProducts().Take(2));

        CommandResult result = _controller.Execute("search cup");

        Assert.Equal("Found 2 product(s).", result.Message);
        Assert.Equal(2, result.Products!.Count);
    }

    [Fact]
    public void Execute_ServiceThrowsInventoryException_ReturnsReadableError()
    {
        _service.ExceptionToThrow = new InventoryException("file is broken");

        CommandResult result = _controller.Execute("list");

        Assert.True(result.IsError);
        Assert.Contains("file is broken", result.Message);
    }

    [Fact]
    public void Execute_ServiceThrowsUnexpectedException_ReturnsReadableError()
    {
        _service.ExceptionToThrow = new InvalidOperationException("boom");

        CommandResult result = _controller.Execute("search cup");

        Assert.True(result.IsError);
        Assert.Contains("Unexpected error", result.Message);
    }
}

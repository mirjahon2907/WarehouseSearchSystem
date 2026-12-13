using WarehouseSearchSystem.Controller;
using WarehouseSearchSystem.Presentation;
using WarehouseSearchSystem.Tests.Fakes;
using Xunit;

namespace WarehouseSearchSystem.Tests;

public class ConsoleViewTests
{
    private static readonly AppInfo Info = new(
        "Test Warehouse App",
        "9.9.9",
        "2026-01-01",
        "Test Developer",
        "dev@example.com");

    private readonly FakeCommandController _controller = new();
    private readonly StringWriter _output = new();

    private void Run(string input)
    {
        new ConsoleView(_controller, new StringReader(input), _output, Info).Run();
    }

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new ConsoleView(null!, new StringReader(string.Empty), _output, Info));
        Assert.Throws<ArgumentNullException>(() => new ConsoleView(_controller, null!, _output, Info));
        Assert.Throws<ArgumentNullException>(() => new ConsoleView(_controller, new StringReader(string.Empty), null!, Info));
        Assert.Throws<ArgumentNullException>(() => new ConsoleView(_controller, new StringReader(string.Empty), _output, null!));
    }

    [Fact]
    public void Run_ShowsApplicationNameVersionAndDate()
    {
        Run("exit" + Environment.NewLine);

        string text = _output.ToString();

        Assert.Contains("Test Warehouse App", text);
        Assert.Contains("9.9.9", text);
        Assert.Contains("2026-01-01", text);
    }

    [Fact]
    public void Run_ShowsDeveloperInformation()
    {
        Run("exit" + Environment.NewLine);

        string text = _output.ToString();

        Assert.Contains("Test Developer", text);
        Assert.Contains("dev@example.com", text);
    }

    [Fact]
    public void Run_ShowsCommandMenu()
    {
        Run("exit" + Environment.NewLine);

        Assert.Contains("fake-command - does something", _output.ToString());
    }

    [Fact]
    public void Run_StopsAfterExitCommand()
    {
        _controller.Results["exit"] = CommandResult.Exit("Goodbye!");

        Run("exit" + Environment.NewLine + "list" + Environment.NewLine);

        Assert.Equal(new[] { "exit" }, _controller.ExecutedCommands.ToArray());
    }

    [Fact]
    public void Run_StopsAtEndOfInput()
    {
        Run(string.Empty);

        Assert.Empty(_controller.ExecutedCommands);
    }

    [Fact]
    public void Run_WaitsForNextCommandAfterEachResult()
    {
        _controller.Results["exit"] = CommandResult.Exit("Goodbye!");

        Run("one" + Environment.NewLine + "two" + Environment.NewLine + "exit" + Environment.NewLine);

        Assert.Equal(new[] { "one", "two", "exit" }, _controller.ExecutedCommands.ToArray());
    }

    [Fact]
    public void Run_PrintsProductDetailsInTable()
    {
        _controller.Results["list"] = CommandResult.WithProducts(TestData.SampleProducts(), "All products");

        Run("list" + Environment.NewLine);

        string text = _output.ToString();

        Assert.Contains("Porcelain Dinner Plate", text);
        Assert.Contains("8.50", text);
        Assert.Contains("Quantity", text);
    }

    [Fact]
    public void Run_PrintsErrorMessagesWithPrefix()
    {
        _controller.Results["bad"] = CommandResult.Error("something went wrong");

        Run("bad" + Environment.NewLine);

        Assert.Contains("[ERROR] something went wrong", _output.ToString());
    }

    [Fact]
    public void Run_NoProducts_PrintsMessageWithoutTable()
    {
        _controller.Results["find"] = CommandResult.WithProducts(Array.Empty<WarehouseSearchSystem.Domain.Product>(), "No products found.");

        Run("find" + Environment.NewLine);

        string text = _output.ToString();

        Assert.Contains("No products found.", text);
        Assert.DoesNotContain("Quantity", text);
    }
}

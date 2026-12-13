using System.Globalization;
using WarehouseSearchSystem.Controller;
using WarehouseSearchSystem.Domain;

namespace WarehouseSearchSystem.Presentation;

/// <summary>Console user interface: shows the header, reads commands and prints the results.</summary>
public class ConsoleView
{
    private readonly ICommandController _controller;
    private readonly TextReader _input;
    private readonly TextWriter _output;
    private readonly AppInfo _appInfo;

    public ConsoleView(ICommandController controller, TextReader input, TextWriter output, AppInfo appInfo)
    {
        _controller = controller ?? throw new ArgumentNullException(nameof(controller));
        _input = input ?? throw new ArgumentNullException(nameof(input));
        _output = output ?? throw new ArgumentNullException(nameof(output));
        _appInfo = appInfo ?? throw new ArgumentNullException(nameof(appInfo));
    }

    public void Run()
    {
        ShowHeader();
        ShowMenu();

        while (true)
        {
            _output.WriteLine();
            _output.Write("> ");

            string? line = _input.ReadLine();

            if (line is null)
            {
                break;
            }

            CommandResult result = _controller.Execute(line);
            ShowResult(result);

            if (result.IsExit)
            {
                break;
            }
        }
    }

    private void ShowHeader()
    {
        _output.WriteLine("========================================================");
        _output.WriteLine($" {_appInfo.Name}");
        _output.WriteLine($" Version: {_appInfo.Version}    Created: {_appInfo.CreatedOn}");
        _output.WriteLine($" Developer: {_appInfo.DeveloperName} ({_appInfo.DeveloperEmail})");
        _output.WriteLine("========================================================");
    }

    private void ShowMenu()
    {
        _output.WriteLine();
        _output.WriteLine("Available commands:");

        foreach (string line in _controller.Menu)
        {
            _output.WriteLine("  " + line);
        }
    }

    private void ShowResult(CommandResult result)
    {
        _output.WriteLine();
        _output.WriteLine(result.IsError ? $"[ERROR] {result.Message}" : result.Message);

        if (result.Products is { Count: > 0 })
        {
            _output.WriteLine();
            ShowTable(result.Products);
        }
    }

    private void ShowTable(IReadOnlyList<Product> products)
    {
        string[] prices = products.Select(p => p.Price.ToString("F2", CultureInfo.InvariantCulture)).ToArray();

        int idWidth = Math.Max("ID".Length, products.Max(p => p.Id.ToString(CultureInfo.InvariantCulture).Length));
        int nameWidth = Math.Max("Name".Length, products.Max(p => p.Name.Length));
        int categoryWidth = Math.Max("Category".Length, products.Max(p => p.Category.Length));
        int priceWidth = Math.Max("Price".Length, prices.Max(p => p.Length));
        int quantityWidth = Math.Max("Quantity".Length, products.Max(p => p.Quantity.ToString(CultureInfo.InvariantCulture).Length));

        string header =
            $"{"ID".PadRight(idWidth)} | {"Name".PadRight(nameWidth)} | {"Category".PadRight(categoryWidth)} | {"Price".PadLeft(priceWidth)} | {"Quantity".PadLeft(quantityWidth)}";

        _output.WriteLine(header);
        _output.WriteLine(new string('-', header.Length));

        for (int i = 0; i < products.Count; i++)
        {
            Product p = products[i];
            _output.WriteLine(
                $"{p.Id.ToString(CultureInfo.InvariantCulture).PadRight(idWidth)} | {p.Name.PadRight(nameWidth)} | {p.Category.PadRight(categoryWidth)} | {prices[i].PadLeft(priceWidth)} | {p.Quantity.ToString(CultureInfo.InvariantCulture).PadLeft(quantityWidth)}");
        }
    }
}

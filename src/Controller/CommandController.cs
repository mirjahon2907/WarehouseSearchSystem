using System.Globalization;
using System.Text.RegularExpressions;
using WarehouseSearchSystem.Domain;

namespace WarehouseSearchSystem.Controller;

public class CommandController : ICommandController
{
    private static readonly Regex KeyValuePattern =
        new("(?<key>[A-Za-z]+)=(?<value>\"[^\"]*\"|\\S+)", RegexOptions.Compiled);

    private static readonly Dictionary<string, SortField> SortFields = new(StringComparer.OrdinalIgnoreCase)
    {
        ["id"] = SortField.Id,
        ["name"] = SortField.Name,
        ["category"] = SortField.Category,
        ["price"] = SortField.Price,
        ["quantity"] = SortField.Quantity,
    };

    private readonly IProductService _service;

    public CommandController(IProductService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    public IReadOnlyList<string> Menu { get; } = new[]
    {
        "help                              - show this list of commands",
        "list [field] [desc]               - show all products sorted by id, name, category, price or quantity",
        "search <text>                     - find products whose name contains the text",
        "search key=value ...              - find products by a combination of parameters:",
        "                                    id=<number> name=<text> category=<text> min=<price> max=<price>",
        "                                    (use quotes for text with spaces, e.g. name=\"dinner plate\")",
        "exit                              - close the application",
    };

    public CommandResult Execute(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return CommandResult.Error("Please enter a command. Type 'help' to see the list of commands.");
        }

        string[] parts = input.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        string command = parts[0].ToLowerInvariant();
        string arguments = parts.Length > 1 ? parts[1] : string.Empty;

        try
        {
            return command switch
            {
                "help" => CommandResult.Info("Available commands:" + Environment.NewLine + string.Join(Environment.NewLine, Menu)),
                "list" => List(arguments),
                "search" => Search(arguments),
                "exit" => CommandResult.Exit("Goodbye!"),
                _ => CommandResult.Error($"Unknown command '{parts[0]}'. Type 'help' to see the list of commands."),
            };
        }
        catch (InventoryException ex)
        {
            return CommandResult.Error($"Inventory problem: {ex.Message}");
        }
        catch (Exception ex)
        {
            return CommandResult.Error($"Unexpected error: {ex.Message}");
        }
    }

    private CommandResult List(string arguments)
    {
        SortField sortField = SortField.Id;
        bool descending = false;

        foreach (string token in arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (token.Equals("desc", StringComparison.OrdinalIgnoreCase))
            {
                descending = true;
            }
            else if (token.Equals("asc", StringComparison.OrdinalIgnoreCase))
            {
                descending = false;
            }
            else if (SortFields.TryGetValue(token, out SortField field))
            {
                sortField = field;
            }
            else
            {
                return CommandResult.Error(
                    $"Unknown option '{token}'. Use: list [id|name|category|price|quantity] [asc|desc].");
            }
        }

        IReadOnlyList<Product> products = _service.GetAllSorted(sortField, descending);
        string order = descending ? "descending" : "ascending";

        if (products.Count == 0)
        {
            return CommandResult.WithProducts(products, "The inventory is empty.");
        }

        return CommandResult.WithProducts(
            products,
            $"All products sorted by {sortField.ToString().ToLowerInvariant()} ({order}): {products.Count} item(s).");
    }

    private CommandResult Search(string arguments)
    {
        if (string.IsNullOrWhiteSpace(arguments))
        {
            return CommandResult.Error(
                "Nothing to search for. Use: search <text> or search id=<number> name=<text> category=<text> min=<price> max=<price>.");
        }

        ProductSearchCriteria criteria = new();

        if (!arguments.Contains('='))
        {
            criteria.Name = arguments.Trim();
        }
        else
        {
            string? parseError = FillCriteria(criteria, arguments);

            if (parseError is not null)
            {
                return CommandResult.Error(parseError);
            }
        }

        if (criteria.IsEmpty)
        {
            return CommandResult.Error("Please give at least one search value.");
        }

        if (criteria.MinPrice > criteria.MaxPrice)
        {
            return CommandResult.Error("Minimum price cannot be greater than maximum price.");
        }

        IReadOnlyList<Product> products = _service.Search(criteria);

        return products.Count == 0
            ? CommandResult.WithProducts(products, "No products found.")
            : CommandResult.WithProducts(products, $"Found {products.Count} product(s).");
    }

    private static string? FillCriteria(ProductSearchCriteria criteria, string arguments)
    {
        string leftover = KeyValuePattern.Replace(arguments, string.Empty).Trim();

        if (leftover.Length > 0)
        {
            return $"Could not understand '{leftover}'. Search parameters must look like key=value.";
        }

        foreach (Match match in KeyValuePattern.Matches(arguments))
        {
            string key = match.Groups["key"].Value.ToLowerInvariant();
            string value = match.Groups["value"].Value.Trim('"').Trim();

            switch (key)
            {
                case "id":
                    if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
                    {
                        return $"Invalid id '{value}'. The id must be a whole number.";
                    }

                    criteria.Id = id;
                    break;
                case "name":
                    criteria.Name = value;
                    break;
                case "category":
                    criteria.Category = value;
                    break;
                case "min":
                    if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal min))
                    {
                        return $"Invalid minimum price '{value}'. Use a number such as 5 or 5.50.";
                    }

                    criteria.MinPrice = min;
                    break;
                case "max":
                    if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal max))
                    {
                        return $"Invalid maximum price '{value}'. Use a number such as 20 or 19.99.";
                    }

                    criteria.MaxPrice = max;
                    break;
                default:
                    return $"Unknown search parameter '{key}'. Allowed: id, name, category, min, max.";
            }
        }

        return null;
    }
}

using System.Globalization;
using WarehouseSearchSystem.Domain;

namespace WarehouseSearchSystem.DataAccess;

/// <summary>
/// Reads products from a text file. One product per line in the format:
/// Id;Name;Category;Price;Quantity. Empty lines and lines starting with '#' are ignored.
/// </summary>
public class TextFileProductRepository : IProductRepository
{
    private const char Separator = ';';
    private const int FieldCount = 5;

    private readonly string _filePath;

    public TextFileProductRepository(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("File path must not be empty.", nameof(filePath));
        }

        _filePath = filePath;
    }

    public IReadOnlyList<Product> GetAll()
    {
        string[] lines = ReadLines();
        var products = new List<Product>();
        var usedIds = new HashSet<int>();

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            int lineNumber = i + 1;

            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            Product product = ParseLine(line, lineNumber);

            if (!usedIds.Add(product.Id))
            {
                throw new InventoryException($"Line {lineNumber}: duplicate product ID {product.Id}.");
            }

            products.Add(product);
        }

        return products;
    }

    private string[] ReadLines()
    {
        if (!File.Exists(_filePath))
        {
            throw new InventoryException($"Inventory file was not found: {_filePath}");
        }

        try
        {
            return File.ReadAllLines(_filePath);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            throw new InventoryException($"Inventory file could not be read: {ex.Message}", ex);
        }
    }

    private static Product ParseLine(string line, int lineNumber)
    {
        string[] fields = line.Split(Separator);

        if (fields.Length != FieldCount)
        {
            throw new InventoryException(
                $"Line {lineNumber}: expected {FieldCount} fields (Id;Name;Category;Price;Quantity) but found {fields.Length}.");
        }

        if (!int.TryParse(fields[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0)
        {
            throw new InventoryException($"Line {lineNumber}: ID must be a positive whole number.");
        }

        string name = fields[1].Trim();
        string category = fields[2].Trim();

        if (name.Length == 0)
        {
            throw new InventoryException($"Line {lineNumber}: product name must not be empty.");
        }

        if (category.Length == 0)
        {
            throw new InventoryException($"Line {lineNumber}: product category must not be empty.");
        }

        if (!decimal.TryParse(fields[3].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price) || price < 0)
        {
            throw new InventoryException($"Line {lineNumber}: price must be a number that is not negative.");
        }

        if (!int.TryParse(fields[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int quantity) || quantity < 0)
        {
            throw new InventoryException($"Line {lineNumber}: quantity must be a whole number that is not negative.");
        }

        return new Product
        {
            Id = id,
            Name = name,
            Category = category,
            Price = price,
            Quantity = quantity,
        };
    }
}

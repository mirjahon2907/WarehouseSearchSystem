using WarehouseSearchSystem.DataAccess;
using WarehouseSearchSystem.Domain;
using Xunit;

namespace WarehouseSearchSystem.Tests;

public class TextFileProductRepositoryTests : IDisposable
{
    private readonly string _directory;

    public TextFileProductRepositoryTests()
    {
        _directory = Path.Combine(Path.GetTempPath(), "warehouse-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_directory);
    }

    public void Dispose()
    {
        Directory.Delete(_directory, recursive: true);
    }

    private TextFileProductRepository CreateRepository(params string[] lines)
    {
        string path = Path.Combine(_directory, "inventory.txt");
        File.WriteAllLines(path, lines);

        return new TextFileProductRepository(path);
    }

    [Fact]
    public void Constructor_EmptyPath_Throws()
    {
        Assert.Throws<ArgumentException>(() => new TextFileProductRepository("  "));
    }

    [Fact]
    public void GetAll_ValidFile_ReturnsAllProducts()
    {
        var repository = CreateRepository(
            "1;Porcelain Dinner Plate;Plates;8.50;120",
            "2;Glass Tea Cup;Cups;3.75;150");

        var products = repository.GetAll();

        Assert.Equal(2, products.Count);
    }

    [Fact]
    public void GetAll_ValidFile_ParsesEveryField()
    {
        var repository = CreateRepository("7;Glass Tea Cup;Cups;3.75;150");

        Product product = repository.GetAll()[0];

        Assert.Equal(7, product.Id);
        Assert.Equal("Glass Tea Cup", product.Name);
        Assert.Equal("Cups", product.Category);
        Assert.Equal(3.75m, product.Price);
        Assert.Equal(150, product.Quantity);
    }

    [Fact]
    public void GetAll_CommentsAndBlankLines_AreIgnored()
    {
        var repository = CreateRepository(
            "# Id;Name;Category;Price;Quantity",
            string.Empty,
            "1;Glass Tea Cup;Cups;3.75;150",
            "   ");

        Assert.Equal(1, repository.GetAll().Count);
    }

    [Fact]
    public void GetAll_ExtraSpacesAroundFields_AreTrimmed()
    {
        var repository = CreateRepository(" 1 ; Glass Tea Cup ; Cups ; 3.75 ; 150 ");

        Assert.Equal("Glass Tea Cup", repository.GetAll()[0].Name);
    }

    [Fact]
    public void GetAll_EmptyFile_ReturnsEmptyList()
    {
        var repository = CreateRepository();

        Assert.Empty(repository.GetAll());
    }

    [Fact]
    public void GetAll_MissingFile_ThrowsInventoryException()
    {
        var repository = new TextFileProductRepository(Path.Combine(_directory, "missing.txt"));

        Assert.Throws<InventoryException>(() => repository.GetAll());
    }

    [Fact]
    public void GetAll_WrongNumberOfFields_ThrowsWithLineNumber()
    {
        var repository = CreateRepository(
            "1;Glass Tea Cup;Cups;3.75;150",
            "2;Only Three;Fields");

        var exception = Assert.Throws<InventoryException>(() => repository.GetAll());

        Assert.Contains("Line 2", exception.Message);
    }

    [Fact]
    public void GetAll_InvalidId_Throws()
    {
        var repository = CreateRepository("abc;Glass Tea Cup;Cups;3.75;150");

        Assert.Throws<InventoryException>(() => repository.GetAll());
    }

    [Fact]
    public void GetAll_ZeroId_Throws()
    {
        var repository = CreateRepository("0;Glass Tea Cup;Cups;3.75;150");

        Assert.Throws<InventoryException>(() => repository.GetAll());
    }

    [Fact]
    public void GetAll_EmptyName_Throws()
    {
        var repository = CreateRepository("1; ;Cups;3.75;150");

        Assert.Throws<InventoryException>(() => repository.GetAll());
    }

    [Fact]
    public void GetAll_EmptyCategory_Throws()
    {
        var repository = CreateRepository("1;Glass Tea Cup; ;3.75;150");

        Assert.Throws<InventoryException>(() => repository.GetAll());
    }

    [Fact]
    public void GetAll_InvalidPrice_Throws()
    {
        var repository = CreateRepository("1;Glass Tea Cup;Cups;cheap;150");

        Assert.Throws<InventoryException>(() => repository.GetAll());
    }

    [Fact]
    public void GetAll_NegativePrice_Throws()
    {
        var repository = CreateRepository("1;Glass Tea Cup;Cups;-1;150");

        Assert.Throws<InventoryException>(() => repository.GetAll());
    }

    [Fact]
    public void GetAll_InvalidQuantity_Throws()
    {
        var repository = CreateRepository("1;Glass Tea Cup;Cups;3.75;many");

        Assert.Throws<InventoryException>(() => repository.GetAll());
    }

    [Fact]
    public void GetAll_NegativeQuantity_Throws()
    {
        var repository = CreateRepository("1;Glass Tea Cup;Cups;3.75;-5");

        Assert.Throws<InventoryException>(() => repository.GetAll());
    }

    [Fact]
    public void GetAll_DuplicateId_Throws()
    {
        var repository = CreateRepository(
            "1;Glass Tea Cup;Cups;3.75;150",
            "1;Ceramic Coffee Mug;Cups;4.99;200");

        var exception = Assert.Throws<InventoryException>(() => repository.GetAll());

        Assert.Contains("duplicate", exception.Message);
    }
}

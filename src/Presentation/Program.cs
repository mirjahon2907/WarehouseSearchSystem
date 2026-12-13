using WarehouseSearchSystem.Controller;
using WarehouseSearchSystem.DataAccess;
using WarehouseSearchSystem.Domain;
using WarehouseSearchSystem.Presentation;
using WarehouseSearchSystem.Service;

// Composition root: the only place where the layers are connected to each other.
string inventoryPath = args.Length > 0
    ? args[0]
    : Path.Combine(AppContext.BaseDirectory, "Data", "inventory.txt");

IProductRepository repository = new TextFileProductRepository(inventoryPath);
IProductService service = new ProductService(repository);
ICommandController controller = new CommandController(service);

var appInfo = new AppInfo(
    Name: "Tableware and Household Goods Warehouse Search System",
    Version: "1.0.0",
    CreatedOn: "2026-12-04",
    DeveloperName: "Mirjakhon Bobonazarov",
    DeveloperEmail: "mirjahonbobonazarov5@gmail.com");

new ConsoleView(controller, Console.In, Console.Out, appInfo).Run();

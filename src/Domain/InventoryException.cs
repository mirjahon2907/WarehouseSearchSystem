namespace WarehouseSearchSystem.Domain;

/// <summary>Thrown when the inventory data cannot be read or is not valid.</summary>
public class InventoryException : Exception
{
    public InventoryException(string message)
        : base(message)
    {
    }

    public InventoryException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

namespace WarehouseSearchSystem.Controller;

/// <summary>Turns text commands from the user into calls to the service layer.</summary>
public interface ICommandController
{
    /// <summary>Lines of the command menu shown to the user.</summary>
    IReadOnlyList<string> Menu { get; }

    CommandResult Execute(string input);
}

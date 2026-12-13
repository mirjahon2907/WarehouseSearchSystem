using WarehouseSearchSystem.Controller;

namespace WarehouseSearchSystem.Tests.Fakes;

internal sealed class FakeCommandController : ICommandController
{
    public Dictionary<string, CommandResult> Results { get; } = new();

    public List<string> ExecutedCommands { get; } = new();

    public IReadOnlyList<string> Menu { get; } = new[] { "fake-command - does something" };

    public CommandResult Execute(string input)
    {
        ExecutedCommands.Add(input);

        return Results.TryGetValue(input, out CommandResult? result)
            ? result
            : CommandResult.Info("ok");
    }
}

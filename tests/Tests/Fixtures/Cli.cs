namespace Tests.Fixtures;

internal static class Cli
{
    internal static string Path { get; } = System.IO.Path.Combine(AppContext.BaseDirectory, "Fixtures.Cli.dll");
}

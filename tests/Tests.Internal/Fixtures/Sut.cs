using System.Reflection;
using Fixtures;
using SimpleExec;

namespace Tests.Internal.Fixtures;

internal static class Sut
{
    private static IReadOnlyCollection<Assembly> Assemblies { get; } =
    [
        // SimpleExec
        typeof(Command).Assembly
    ];

    private static IReadOnlyCollection<TypeInfo> Types { get; } =
    [
        .. Assemblies.SelectMany(a => a.DefinedTypes).Where(t => !t.IsCompilerGenerated() && !t.HasGeneratedName())
    ];

    internal static IEnumerable<TypeInfo> TypesInInternalNamespaces { get; } =
        Types.Where(t => t.Namespace != null && t.Namespace.Contains("Internal", StringComparison.OrdinalIgnoreCase));

    internal static IReadOnlyCollection<MethodInfo> Methods { get; } = [.. Types.SelectMany(t => t.DeclaredMethods)];

    internal static IEnumerable<MethodInfo> MethodsRequiringTokens { get; } =
        Methods.Where(m => m.IsAsync() && !m.IsFromPublicInterface());

    internal static IEnumerable<MethodInfo> MethodsForExternalCalls { get; } = Methods.Where(m => m.IsExternallyCallable());

    internal static IEnumerable<MethodInfo> MethodsForInternalCalls { get; } = Methods.Where(m => !m.IsExternallyCallable());

    private static bool IsExternallyCallable(this MethodInfo method) =>
        (method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly) && method.DeclaringType!.IsPubliclyVisible();
}

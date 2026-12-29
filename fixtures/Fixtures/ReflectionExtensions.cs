using System.Reflection;

namespace Fixtures;

public static class ReflectionExtensions
{
    public static bool IsPubliclyVisible(this Type type) =>
        type.IsPublic || (type.IsNestedPublic && type.DeclaringType!.IsPubliclyVisible());

    public static bool IsCompilerGenerated(this TypeInfo type) =>
        type.GetCustomAttribute<System.Runtime.CompilerServices.CompilerGeneratedAttribute>() is not null;

#if NET10_0
    public static bool HasGeneratedName(this TypeInfo type) => type.Name.StartsWith('<');
#else
    public static bool HasGeneratedName(this TypeInfo type) => type.Name.StartsWith('<', StringComparison.Ordinal);
#endif

    public static bool IsFromPublicInterface(this MethodInfo method) =>
        method.DeclaringType is not null &&
        !method.DeclaringType.IsInterface &&
        method.DeclaringType.GetInterfaces()
            .Where(i => i.IsPubliclyVisible())
            .Select(method.DeclaringType.GetInterfaceMap)
            .Any(map => map.TargetMethods.Any(m => m == method));

#pragma warning disable VSTHRD200 // Avoid "Async" suffix in names of methods that do not return an awaitable type
    public static bool IsAsync(this MethodInfo method) => typeof(Task).IsAssignableFrom(method.ReturnType);
#pragma warning restore VSTHRD200
}

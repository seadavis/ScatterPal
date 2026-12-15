using System.Reflection;
using System.Runtime.CompilerServices;

namespace NCounter;

internal static class TestDiscovery
{
    public static MethodInfo[] Discover(Assembly assembly)
    {
        const BindingFlags flags = BindingFlags.DeclaredOnly | BindingFlags.Public
            | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;

        return assembly.GetTypes()
            .SelectMany(type => type.GetMethods(flags))
            .Where(method => method.IsDefined(typeof(TestAttribute), inherit: false))
            .OrderBy(method => method.DeclaringType!.FullName, StringComparer.Ordinal)
            .ThenBy(method => method.Name, StringComparer.Ordinal)
            .ToArray();
    }

    public static void Execute(MethodInfo method)
    {
        var type = method.DeclaringType!;
        if (!method.IsPublic || method.IsAbstract || method.ContainsGenericParameters ||
            method.ReturnType != typeof(void) || method.GetParameters().Length != 0 ||
            method.IsDefined(typeof(AsyncStateMachineAttribute), inherit: false))
        {
            throw new InvalidOperationException(
                $"[Test] {type.Name}.{method.Name} must be a public, non-generic, synchronous void method with no parameters.");
        }

        // Only create a fixture when actually executing a selected instance test.
        Action run = method.IsStatic
            ? method.CreateDelegate<Action>()
            : method.CreateDelegate<Action>(Activator.CreateInstance(type));
        run();
    }
}

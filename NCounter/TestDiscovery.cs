using NCounter.Attributes;
using System.Reflection;
using System.Reflection.Metadata;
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

    public static void Execute(MethodInfo method, GeneratorCollection collection)
    {
        var type = method.DeclaringType!;
        if (!method.IsPublic || method.IsAbstract || method.ContainsGenericParameters ||
            method.ReturnType != typeof(void) ||
            method.IsDefined(typeof(AsyncStateMachineAttribute), inherit: false))
        {
            throw new InvalidOperationException(
                $"[Test] {type.Name}.{method.Name} must be a public, non-generic, synchronous void metho");
        }

        var parameter = method.GetParameters()[0];

        var instance = Activator.CreateInstance(type);

        method.Invoke(instance, [VisitType(parameter.ParameterType, collection)]);

    }

    private static object VisitType(
     Type type,
     GeneratorCollection collection)
    {
        var constructor = type.GetConstructors().Single();
        var parameters = constructor.GetParameters();
        var arguments = new object?[parameters.Length];
        var generator = collection.Get(type);

        foreach (var parameter in parameters)
        {
            if(collection.ContainsPrimitive(parameter.ParameterType))
            {
            
                var applicableConstraints = generator.Constraints
                    .Where(c => string.Equals(
                        c.Property.Name,
                        parameter.Name,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();

                arguments[parameter.Position] = collection
                    .GetValue(parameter.ParameterType)
                    .Generate(applicableConstraints);
            }

            else
            {

            }


        }

        return constructor.Invoke(arguments);
    }
}

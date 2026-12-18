using System.Reflection;
using Microsoft.Testing.Platform.Builder;
using Microsoft.Testing.Platform.Capabilities.TestFramework;

namespace NCounter;

public static class NCounterRunner
{
    public static async Task<int> RunAsync(string[] args, Assembly testAssembly, GeneratorCollection collection)
    {
        var builder = await TestApplication.CreateBuilderAsync(args);
        builder.RegisterTestFramework(
            _ => new FrameworkCapabilities(),
            (_, _) => new NCounterFramework(TestDiscovery.Discover(testAssembly), collection));

        using var app = await builder.BuildAsync();
        return await app.RunAsync();
    }

    private sealed class FrameworkCapabilities : ITestFrameworkCapabilities
    {
        public IReadOnlyCollection<ITestFrameworkCapability> Capabilities => [];
    }
}

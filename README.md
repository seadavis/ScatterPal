# ScatterPal and NCounter

One solution, three sibling projects. Requires the .NET 11 SDK and, for Test Explorer, Visual Studio 2026 with .NET 11 support.

## Run the experiment

1. Open `ScatterPal.slnx` and build the solution.
2. Open **Test → Test Explorer** and choose **Run All**.
3. Expect a green **EmptyTest** and a red **IntentionalFailure**. Open the failure for the exception and stack trace.

From the folder containing the solution, use the CLI instead if preferred.

```sh
dotnet build
dotnet test --list-tests
dotnet test --output Detailed
```

To run the same test application directly, including when debugging the framework, use the following commands.

```sh
dotnet run --project ScatterPal.Tests -- --list-tests
dotnet run --project ScatterPal.Tests -- --output Detailed
```

The full run deliberately exits with a failure. Remove the throw in `ScatterPal.Tests/SmokeTests.cs` and rebuild to see both tests pass.

## Follow the code

- **ScatterPal** contains a small C# 15 Markdown model. There is no parser yet.
- **ScatterPal.Tests** passes its assembly to NCounter in `Program.cs`. Add a test anywhere in this project by importing `NCounter` and marking a method with `[Test]`.
- **NCounter** uses reflection in `TestDiscovery.cs` to find attributed methods. `NCounterFramework.cs` reports them to Microsoft.Testing.Platform and invokes only selected tests. The project has no xUnit dependency.

## Add a test

```csharp
using NCounter;

public class MoreTests
{
    [Test]
    public void AnotherExample()
    {
    }
}
```

Rebuild to discover the new test. No registration is required. Use uniquely named, public, synchronous, parameterless void methods in non-generic classes. Static methods work too. Each instance test gets a fresh fixture with a public parameterless constructor. An exception fails the test.

This prototype supports unfiltered runs and test UID selection. Reflection discovery assumes an untrimmed build.

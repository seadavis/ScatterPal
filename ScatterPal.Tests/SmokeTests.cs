using NCounter;

namespace ScatterPal.Tests;

public static class SmokeTests
{
    [Test]
    public static void EmptyTest()
    {
    }

    [Test]
    public static void IntentionalFailure()
    {
        throw new InvalidOperationException("Intentional failure from ScatterPal.Tests.");
    }
}

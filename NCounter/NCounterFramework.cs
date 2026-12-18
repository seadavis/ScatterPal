using System.Reflection;
using Microsoft.Testing.Platform.Extensions.Messages;
using Microsoft.Testing.Platform.Extensions.TestFramework;
using Microsoft.Testing.Platform.Requests;

namespace NCounter;

internal sealed class NCounterFramework(MethodInfo[] tests, GeneratorCollection collection) : ITestFramework, IDataProducer
{
    public Type[] DataTypesProduced => [typeof(TestNodeUpdateMessage)];
    public string Uid => "NCounter";
    public string Version => "0.1.0";
    public string DisplayName => "NCounter";
    public string Description => "Discovers and runs methods marked with [Test].";
    public Task<bool> IsEnabledAsync() => Task.FromResult(true);

    public Task<CreateTestSessionResult> CreateTestSessionAsync(CreateTestSessionContext context)
        => Task.FromResult(new CreateTestSessionResult { IsSuccess = true });

    public Task<CloseTestSessionResult> CloseTestSessionAsync(CloseTestSessionContext context)
        => Task.FromResult(new CloseTestSessionResult { IsSuccess = true });

    public async Task ExecuteRequestAsync(ExecuteRequestContext context)
    {
        try
        {
            if (context.Request is not DiscoverTestExecutionRequest and not RunTestExecutionRequest)
                throw new NotSupportedException(context.Request.GetType().Name);

            var request = (TestExecutionRequest)context.Request;
            foreach (var method in tests)
            {
                context.CancellationToken.ThrowIfCancellationRequested();
                var type = method.DeclaringType!;
                var uid = new TestNodeUid($"{type.FullName}.{method.Name}");
                if (!Matches(request.Filter, uid))
                    continue;

                var identity = new TestMethodIdentifierProperty(
                    type.Assembly.FullName!, type.Namespace ?? "", type.Name,
                    method.Name, 0, [], "System.Void");

                async Task ReportAsync(TestNodeStateProperty state)
                {
                    var node = new TestNode
                    {
                        Uid = uid,
                        DisplayName = method.Name,
                        Properties = new PropertyBag(identity, state)
                    };
                    await context.MessageBus.PublishAsync(this,
                        new TestNodeUpdateMessage(request.Session.SessionUid, node));
                }

                if (request is DiscoverTestExecutionRequest)
                {
                    await ReportAsync(DiscoveredTestNodeStateProperty.CachedInstance);
                    continue;
                }

                await ReportAsync(InProgressTestNodeStateProperty.CachedInstance);
                TestNodeStateProperty result;
                try
                {
                    TestDiscovery.Execute(method, collection);
                    result = PassedTestNodeStateProperty.CachedInstance;
                }
                catch (Exception error)
                {
                    result = new FailedTestNodeStateProperty(error);
                }
                await ReportAsync(result);
            }
        }
        finally
        {
            context.Complete();
        }
    }

    private static bool Matches(ITestExecutionFilter filter, TestNodeUid uid) => filter switch
    {
        NopFilter => true,
        TestNodeUidListFilter selected => selected.TestNodeUids.Any(id => id.Value == uid.Value),
        _ => throw new NotSupportedException($"Unsupported filter: {filter.GetType().Name}")
    };
}

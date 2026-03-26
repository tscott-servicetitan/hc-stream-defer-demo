using HotChocolate.Execution;
using HotChocolate.Execution.Instrumentation;
using HotChocolate.Execution.Processing;

namespace StreamAndDefer.Instrumentation;

public class ExecutionEventListener : ExecutionDiagnosticEventListener
{
    public override IDisposable ExecuteDeferredTask()
    {
        Console.WriteLine($"{nameof(ExecutionEventListener)}.{nameof(ExecuteDeferredTask)} executed");
        return base.ExecuteDeferredTask();
    }

    public override IDisposable ExecuteStream(IOperation operation)
    {
        Console.WriteLine($"{nameof(ExecutionEventListener)}.{nameof(ExecuteStream)} executed");
        return base.ExecuteStream(operation);
    }
}

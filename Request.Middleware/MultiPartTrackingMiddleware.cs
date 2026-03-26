using HotChocolate.Execution;
using RequestDelegate = HotChocolate.Execution.RequestDelegate;

namespace StreamAndDefer.Request.Middleware;

public class MultiPartTrackingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(IRequestContext context)
    {
        // 1. Execute the GraphQL request pipeline
        await next(context);

        // 2. Check if the result is a stream (used by @defer and @stream)
        if (context.Result is IResponseStream responseStream)
        {
            // 3. Wrap the stream with our tracking logic
            context.Result = new TrackingResponseStream(responseStream);
        }
        // Note: Standard single responses (IQueryResult) are ignored here
    }
}

public class TrackingResponseStream(IResponseStream innerResponseStream) : IResponseStream
{
    public async ValueTask DisposeAsync()
    {
        await innerResponseStream.DisposeAsync();
    }

    public void RegisterForCleanup(Func<ValueTask> clean)
    {
        innerResponseStream.RegisterForCleanup(clean);
    }

    public ExecutionResultKind Kind => innerResponseStream.Kind;
    public IReadOnlyDictionary<string, object?>? ContextData => innerResponseStream.ContextData;
    public IAsyncEnumerable<IOperationResult> ReadResultsAsync()
    {
        return new ResponseStreamEnumerable(innerResponseStream.ReadResultsAsync());
    }
}

public class ResponseStreamEnumerable(IAsyncEnumerable<IOperationResult> inner) : IAsyncEnumerable<IOperationResult>
{
    public IAsyncEnumerator<IOperationResult> GetAsyncEnumerator(CancellationToken cancellationToken = new CancellationToken())
    {
        return new ResponseStreamEnumerator(inner.GetAsyncEnumerator(cancellationToken));
    }
}

public class ResponseStreamEnumerator(IAsyncEnumerator<IOperationResult> inner) : IAsyncEnumerator<IOperationResult>
{
    private bool _isFirst = true;

    public async ValueTask DisposeAsync()
    {
        await inner.DisposeAsync();
    }

    public async ValueTask<bool> MoveNextAsync()
    {
        var hasNext = await inner.MoveNextAsync();
        if (hasNext)
        {
            if (_isFirst)
            {
                Console.WriteLine($"🚀 First Response Chunk Sent (Initial Payload). {Current.ToJson()}");
                _isFirst = false;
            }
            else
            {
                Console.WriteLine($"📦 Subsequent Chunk Sent (Patch. {Current.ToJson()})");
            }
        }
        else
        {
            Console.WriteLine($"fw🛑 Last Response Chunk Sent (Stream Completed). {Current?.ToJson()}");
        }

        return hasNext;
    }

    public IOperationResult Current => inner.Current;
}

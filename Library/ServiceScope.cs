namespace StreamAndDefer.Library;

public class CustomServiceScope(IServiceScope innerScope) : IServiceScope
{
    public void Dispose()
    {
        innerScope.Dispose();
    }

    public IServiceProvider ServiceProvider => innerScope.ServiceProvider;
}

public class CustomServiceScopeFactory(IServiceScopeFactory innerFactory) : IServiceScopeFactory
{
    public IServiceScope CreateScope()
    {
        return new CustomServiceScope(innerFactory.CreateScope());
    }
}

public class SomeService : IDisposable
{
    public bool IsDisposed { get; private set; }

    public void Dispose()
    {
        IsDisposed = true;
    }
}

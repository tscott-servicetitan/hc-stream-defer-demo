using StreamAndDefer.Instrumentation;
using StreamAndDefer.Request.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder
    .AddGraphQL()
    .AddTypes()
    .AddInMemorySubscriptions()
    .AddDiagnosticEventListener<ExecutionEventListener>()
    .UseDefaultPipeline()
    .UseRequest<MultiPartTrackingMiddleware>()
    .ModifyRequestOptions(opt =>
    {
        opt.IncludeExceptionDetails = true;
    })
    .ModifyOptions(opt =>
    {
        opt.EnableDefer = true;
        opt.EnableStream = true;

        opt.SortFieldsByName = true;
    });

var app = builder.Build();

app.UseWebSockets();
app.MapGraphQL();

app.RunWithGraphQLCommands(args);

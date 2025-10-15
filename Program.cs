var builder = WebApplication.CreateBuilder(args);

builder
    .AddGraphQL()
    .AddTypes()
    .ModifyOptions(opt =>
    {
        opt.EnableDefer = true;
        opt.EnableStream = true;
    });

var app = builder.Build();

// app.UseWebSockets();
app.MapGraphQL();

app.RunWithGraphQLCommands(args);

var builder = WebApplication.CreateBuilder(args);

// Добавляем YARP
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

// Добавляем Tenant Resolver
builder.Services.AddSingleton<ITenantResolver, TenantResolver>();

var app = builder.Build();

// Middleware для определения тенанта
app.UseMiddleware<TenantMiddleware>();

// YARP middleware
app.MapReverseProxy();

app.Run();
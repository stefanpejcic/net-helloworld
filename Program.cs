var app = WebApplication.CreateBuilder(args).Build();

// the .NET 8+ images listen on port 8080 by default (ASPNETCORE_HTTP_PORTS)
app.MapGet("/", () => $"Hello, World! (from .NET {Environment.Version} on OpenPanel)");

app.Run();

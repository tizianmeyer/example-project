using HelloWorld.Core;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Serves wwwroot/index.html as the UI.
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/greeting", (string? name) => new { message = Greeter.Greet(name) });
app.MapGet("/api/version", () => new { version = AppVersion.Current });
app.MapGet("/healthz", () => Results.Ok("healthy"));

app.Run();

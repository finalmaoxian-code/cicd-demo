var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapGet("/", () => new
{
    Message = "CI/CD Demo",
    Version = "6.0.0-Broken",

    Slot = Environment.GetEnvironmentVariable(
        "DEPLOYMENT_SLOT") ?? "default"
});

// 故意制造健康检查失败
app.MapGet("/health", () =>
{
    return Results.StatusCode(503);
});

app.Run();

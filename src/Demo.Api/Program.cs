var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapGet("/", () => new
{
    Message = "CI/CD Demo",
    Version = "4.0.0",
    Slot = Environment.GetEnvironmentVariable("DEPLOYMENT_SLOT") ?? "default"
});

app.MapHealthChecks("/health");

app.Run();

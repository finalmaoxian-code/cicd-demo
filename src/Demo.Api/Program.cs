var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapGet("/", () => new
{
    Message = "CI/CD Demo",
    Version = "1.0.0"
});

app.MapHealthChecks("/health");

app.Run();

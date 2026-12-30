using Scalar.AspNetCore;
using QuantAI.Contracts;
using QuantAI.Infrastructure;
using QuantAI.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/api/health", () => Results.Ok(new HealthResponse(
    "QuantAI", "1.0.0", "Healthy", DateTimeOffset.UtcNow)))
    .WithTags("System");

app.MapGet("/api/health/ready", async (QuantAiDbContext db, CancellationToken cancellationToken) =>
{
    var canConnect = await db.Database.CanConnectAsync(cancellationToken);
    var response = new HealthResponse(
        "QuantAI", "1.0.0", canConnect ? "Healthy" : "Unhealthy", DateTimeOffset.UtcNow);

    return canConnect
        ? Results.Ok(response)
        : Results.Json(response, statusCode: StatusCodes.Status503ServiceUnavailable);
}).WithTags("System");

app.Run();

public partial class Program;

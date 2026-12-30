namespace QuantAI.Contracts;

public sealed record HealthResponse(
    string Application, string Version, string Status, DateTimeOffset Timestamp);

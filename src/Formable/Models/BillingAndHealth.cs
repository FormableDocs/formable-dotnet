namespace Formable;

public sealed record BillingResponse(int NumberOfRedliningSessions);

public sealed record HealthResponse(string Status, string Timestamp, double Uptime, string? Version = null);

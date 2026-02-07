namespace AzureIntegration.Core.Models.Context;

public class ExecutionContext
{
    public string CorrelationId { get; init; } = Guid.NewGuid().ToString();
    public string? WorkflowInstanceId { get; init; }
    public string Source { get; init; } = "Unknown";
    public DateTime StartedAtUtc { get; init; } = DateTime.UtcNow;
}
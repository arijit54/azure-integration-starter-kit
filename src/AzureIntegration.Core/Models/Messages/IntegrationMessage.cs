
namespace AzureIntegration.Core.Models.Messages;

public class IntegrationMessage<T>
{
    public required T Payload { get; init; }
    public required ExecutionContext Context { get; init; }
    public IDictionary<string, string> Metadata { get; init; } = new Dictionary<string, string>();
}

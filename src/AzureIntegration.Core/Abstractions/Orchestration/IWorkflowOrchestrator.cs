namespace AzureIntegration.Core.Abstractions.Orchestration;

public interface IWorkflowOrchestrator
{
    Task<string> StartAsync<TInput>(
        string workflowName,
        TInput input,
        ExecutionContext context,
        CancellationToken cancellationToken);
}

namespace AzureIntegration.Core.Abstractions.Context;

public interface IExecutionContextAccessor
{
    ExecutionContext Current { get; set; }
}


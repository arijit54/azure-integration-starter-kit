namespace AzureIntegration.Core.Abstractions.Handlers;

public interface IIntegrationHandler<TRequest, TResponse>
{
    Task<TResponse> HandleAsync(
        TRequest request,
        ExecutionContext context,
        CancellationToken cancellationToken);
}


/* 💡 Pattern
Functions call handlers
Handlers are testable
No Azure dependency */
namespace AzureIntegration.Core.Abstractions.Observability;

public interface IIntegrationLogger
{
    void LogInfo(string message, ExecutionContext context);
    void LogWarning(string message, ExecutionContext context);
    void LogError(Exception exception, ExecutionContext context);
}


/* 📌 This lets you:
Wrap App Insights
Enforce structured logging
Inject CorrelationId automatically */
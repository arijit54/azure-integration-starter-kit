namespace AzureIntegration.Core.Abstractions.Security;

public interface IRequestValidator
{
    Task ValidateAsync(
        object request,
        ExecutionContext context,
        CancellationToken cancellationToken);
}


/* 
OAuth token validation
Schema validation
Signature validation (webhooks) 
*/
namespace AzureIntegration.Core.Models.Results;

public class IntegrationResult
{
    public bool Success { get; init; }
    public string? ErrorCode { get; init; }
    public string? ErrorMessage { get; init; }

    public static IntegrationResult Ok() => new() { Success = true };
    public static IntegrationResult Fail(string code, string message) =>
        new() { Success = false, ErrorCode = code, ErrorMessage = message };
}

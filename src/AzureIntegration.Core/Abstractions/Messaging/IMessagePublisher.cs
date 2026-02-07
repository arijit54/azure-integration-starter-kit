
using AzureIntegration.Core.Models.Messages;

namespace AzureIntegration.Core.Abstractions.Messaging;

public interface IMessagePublisher
{
    Task PublishAsync<T>(
        IntegrationMessage<T> message,
        string destination,
        CancellationToken cancellationToken = default);
}


/* 📌 Note
No Service Bus mentioned
Could be Kafka, RabbitMQ, Event Grid later
That’s Open/Closed Principle in real life. */

using System.Diagnostics;
using AWS.Messaging;
using LambdaNetAspire.Shared.Events;
using Microsoft.Extensions.Logging;

namespace LambdaNetAspire.UsersProcessor.Handlers;

public class UserCreatedEventHandler(ILogger<UserCreatedEventHandler> logger) : IMessageHandler<UserCreatedEvent>
{
    public async Task<MessageProcessStatus> HandleAsync(MessageEnvelope<UserCreatedEvent> messageEnvelope, CancellationToken token = default)
    {
        const string activityName = "UserCreatedEventHandler.HandleAsync";

        using var activity = new ActivitySource(Diagnostics.ServiceName, Diagnostics.ServiceVersion).StartActivity(activityName);
        activity?.SetTag("event.id", messageEnvelope.Message.EventId);
        activity?.SetTag("user.Id", messageEnvelope.Message.UserId);

        logger.LogInformation($"Processing User: EventId={messageEnvelope.Message.EventId}, UserId={messageEnvelope.Message.UserId}");

        try
        {
            await Task.Delay(1000, token); // Simulate processing
            logger.LogInformation($"User successfully processed: EventId={messageEnvelope.Message.EventId}, UserId={messageEnvelope.Message.UserId}");
            return MessageProcessStatus.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, $"Failed to process event {messageEnvelope.Message.EventId}");
            return MessageProcessStatus.Failed();
        }
    }

}

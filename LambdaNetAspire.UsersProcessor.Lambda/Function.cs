using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using LambdaNetAspire.Shared.Events;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry.Instrumentation.AWSLambda;
using OpenTelemetry.Trace;
using System.Diagnostics;
using System.Text.Json;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace LambdaNetAspire.UsersProcessor.Lambda;

public class Function
{
    IHost _host;
    TracerProvider _traceProvider;

    const string activityName = "UserCreatedEventHandler.ProcessMessage";

    public Function()
    {
        var builder = new HostApplicationBuilder();
        builder.AddServiceDefaults();

        _host = builder.Build();
        _traceProvider = _host.Services.GetRequiredService<TracerProvider>();
    }

    /// <summary>
    /// A simple function that takes a string and does a ToUpper
    /// </summary>
    /// <param name="sqsEvent">The event for the Lambda function handler to process.</param>
    /// <param name="context">The ILambdaContext that provides methods for logging and describing the Lambda environment.</param>
    /// <returns></returns>
    public async Task FunctionHandler(SQSEvent sQSEvent, ILambdaContext context)
    {
        await AWSLambdaWrapper.TraceAsync(_traceProvider, async (e, ctx) =>
        {
            foreach (var record in sQSEvent.Records)
            {
                ProcessMessage(record, ctx);
            }
        }, sQSEvent, context);
    }

    private static void ProcessMessage(SQSEvent.SQSMessage message, ILambdaContext context)
    {
        using var activity = Activity.Current?.Source.StartActivity(activityName);

        context.Logger.LogInformation($"Processing message {message.MessageId} Body: {message.Body}");

        var ev = JsonDocument.Parse(
            JsonDocument.Parse(message.Body)
            .RootElement
            .GetProperty("Message")
            .GetString()!)
            .Deserialize<UserCreatedEvent>();

        if (ev is null)
        {
            context.Logger.LogError($"Failed to deserialize message {message.MessageId} to UserCreatedEvent");
            return;
        }

        activity?.SetTag("user.id", ev.UserId);
        activity?.SetTag("event.id", ev.EventId);


        context.Logger.LogInformation($"User processed: {ev.UserId} - {ev.Username}");
    }
}

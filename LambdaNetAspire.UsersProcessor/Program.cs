using LambdaNetAspire.Shared;
using LambdaNetAspire.Shared.Events;
using LambdaNetAspire.UsersProcessor;
using LambdaNetAspire.UsersProcessor.Handlers;
using OpenTelemetry.Resources;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddOpenApi();

var awsResources = new AwsResources();
builder.Configuration.Bind(AwsResources.SectionName, awsResources);

builder.Services.AddAWSMessageBus(bus =>
    bus
        .AddSQSPoller(awsResources.UsersQueue?.QueueUrl ?? string.Empty)
        .AddMessageHandler<UserCreatedEventHandler, UserCreatedEvent>()
);
const string activityName = "Users.Processor";
builder.Services
    .AddOpenTelemetry()
    .ConfigureResource(res => res.AddService(Diagnostics.ServiceName, serviceVersion: Diagnostics.ServiceVersion))
    .WithTracing(tracing =>
        tracing.AddSource(activityName));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapDefaultEndpoints();
app.UseHttpsRedirection();

app.Run();

using AWS.Messaging;
using LambdaNetAspire.Shared;
using LambdaNetAspire.Shared.Events;
using LambdaNetAspire.Shared.Dtos;
using OpenTelemetry.Resources;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

builder.Services.AddAWSLambdaHosting(LambdaEventSource.HttpApi);

AwsResources awsRes = new();
builder.Configuration.Bind(AwsResources.SectionName, awsRes);

builder.Services.AddAWSMessageBus(bus =>
    bus.AddSNSPublisher<UserCreatedEvent>(awsRes.UsersTopic?.UserCreatedTopicArn));


// Add services to the container.
builder.Services.AddProblemDetails();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

const string serviceName = "UsersApi";
const string serviceVersion = "1.0.0";

builder.Services.AddOpenTelemetry()
    .ConfigureResource(res => res.AddService(serviceName: serviceName, serviceVersion: serviceVersion))
    .WithTracing(tracing => tracing.AddSource(serviceName));

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapPost("/users", async (UserDto user, IMessagePublisher msgPub) =>
{
    if (string.IsNullOrWhiteSpace(user?.Username))
    {
        return Results.BadRequest("Username is required.");
    }

    await msgPub.PublishAsync(UserCreatedEvent.Create(user.Username));

    return Results.Accepted();
});

app.MapDefaultEndpoints();
app.UseHttpsRedirection();

app.Run();

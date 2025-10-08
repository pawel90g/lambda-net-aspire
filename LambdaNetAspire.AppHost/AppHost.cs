using Amazon;
using Amazon.Lambda;
using Aspire.Hosting;
using Aspire.Hosting.AWS.Lambda;

var builder = DistributedApplication.CreateBuilder(args);

var awsSdkCfg = builder
    .AddAWSSDKConfig()
    .WithRegion(RegionEndpoint.EUCentral1);

var awsResources = builder.AddAWSCDKStack("UsersProcessingServerlessStack")
    .WithReference(awsSdkCfg);

const string usersQueueName = "UsersQueue";
const string usersTopicName = "UsersTopic";

var usersQueue = awsResources.AddSQSQueue(usersQueueName);
var usersTopic = awsResources.AddSNSTopic(usersTopicName)
    .AddSubscription(usersQueue);

var usersApi = builder
    .AddProject<Projects.LambdaNetAspire_UsersApi>("users-api")
    .WithReference(awsSdkCfg)
    .WithReference(usersTopic)
    .WithHttpHealthCheck("/health");

builder
    .AddProject<Projects.LambdaNetAspire_UsersProcessor>("users-processor")
    .WithReference(awsSdkCfg)
    .WithReference(usersQueue);

builder.AddProject<Projects.LambdaNetAspire_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(usersApi)
    .WaitFor(usersApi);

// #pragma warning disable CA2252 // This API requires opting into preview features
// builder.AddAWSLambdaServiceEmulator();

// var usersApiLambda = builder
//     .AddAWSLambdaFunction<Projects.LambdaNetAspire_UsersApi>("users-api", "LambdaNetAspire.UsersApi")
//     .WithReference(awsSdkCfg)
//     .WithReference(usersTopic);

// builder.AddAWSAPIGatewayEmulator("api-gateway", APIGatewayType.HttpV2,
//     new APIGatewayEmulatorOptions
//     {
//         Port = 5100
//     })
//     .WithReference(usersApiLambda, Method.Any, "/")
//     .WithReference(usersApiLambda, Method.Any, "/{proxy+}");

//     builder.AddAWSLambdaFunction<Projects.LambdaNetAspire_UsersProcessor_Lambda>("users-processor", "LambdaNetAspire.UsersProcessor.Lambda::LambdaNetAspire.UsersProcessor.Lambda.Function.FunctionHandler", new LambdaFunctionOptions
//     {
//         ApplicationLogLevel = ApplicationLogLevel.INFO,
//         LogFormat = LogFormat.JSON
//     })
//     .WithReference(awsSdkCfg)
//     .WithReference(usersQueue)
//     .WithSQSEventSource(usersQueue);

builder.Build().Run();

namespace LambdaNetAspire.Shared;

public class AwsResources
{
    public const string SectionName = "AWS:Resources";

    public QueueResource? UsersQueue { get; set; }
    public TopicResource? UsersTopic { get; set; }

    public class QueueResource
    {
        public string QueueUrl { get; set; } = string.Empty;
    }

    public class TopicResource
    {
        public string UserCreatedTopicArn { get; set; } = string.Empty;
    }
}

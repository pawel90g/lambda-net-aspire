using System;

namespace LambdaNetAspire.Shared.Events;

public class UserCreatedEvent : BaseEvent
{
    public Guid UserId { get; private set; } = Guid.Empty;
    public string Username { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    
    public static UserCreatedEvent Create(string username) =>
        new()
        {
            UserId = Guid.NewGuid(),
            Username = username,
            CreatedAt = DateTime.UtcNow
        };
}

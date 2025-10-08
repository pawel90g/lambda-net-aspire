using System;

namespace LambdaNetAspire.Shared.Dtos;

public class UserDto
{
    public string Username { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

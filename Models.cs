namespace AuthApi;

public sealed record RegisterRequest(string Username, string Password, string? Role);

public sealed record LoginRequest(string Username, string Password);

public sealed record AuthResponse(string Token, string Username, string Role, DateTime ExpiresAtUtc);

public sealed class UserRecord
{
    public required Guid Id { get; init; }
    public required string Username { get; init; }
    public required string PasswordHash { get; init; }
    public required string Role { get; init; }
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
}

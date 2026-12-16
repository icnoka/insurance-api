namespace insurance_api.Models;

public sealed record RegisterRequest(string Email, string Password, string? Role);

public sealed record LoginRequest(string Email, string Password);

public sealed record AuthResponse(string AccessToken, DateTime ExpiresAtUtc, string UserId, string Email, IReadOnlyCollection<string> Roles);

public sealed record CreateUserRequest(string Email, string Password, string? Role);

public sealed record AssignRoleRequest(string Role);

public sealed record CreateRoleRequest(string Name);

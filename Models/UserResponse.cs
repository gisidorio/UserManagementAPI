namespace UserManagementAPI.Models;

/// <summary>A user returned by the API.</summary>
public sealed record UserResponse(int Id, string Name, string Email);

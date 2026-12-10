using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models;

/// <summary>Data required to create a user.</summary>
public sealed record CreateUserRequest
{
    [Required, StringLength(100)]
    public required string Name { get; init; }

    [Required, EmailAddress, StringLength(254)]
    public required string Email { get; init; }
}

using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models;

/// <summary>Data used to update an existing user.</summary>
public sealed record UpdateUserRequest
{
    [Required, StringLength(100)]
    public required string Name { get; init; }

    [Required, EmailAddress, StringLength(254)]
    public required string Email { get; init; }
}

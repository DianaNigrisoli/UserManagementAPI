using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models;

public sealed class User
{
    public int Id { get; init; }

    [Required]
    [StringLength(100)] 
    public string Name { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;
}
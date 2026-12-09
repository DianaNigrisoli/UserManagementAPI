using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models;

public sealed class LoginRequest
{
    [Required]
    public string Username { get; init; } = "";

    [Required]
    public string Password { get; init; } = "";
}
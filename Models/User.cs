using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models;

public sealed class User : IValidatableObject
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(
    ValidationContext validationContext)
    {
        if ((Name?.Trim().Length ?? 0) < 2)
        {
            yield return new ValidationResult(
                "Name must contain at least 2 characters after trimming.",
                new[] { nameof(Name) });
        }
    }
}
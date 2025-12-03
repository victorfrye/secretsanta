using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace VictorFrye.SecretSanta.Core;

/// <summary>
/// Represents a participant in the Secret Santa event.
/// </summary>
public record Participant
{
    [Required]
    [Description("The unique identifier for the participant")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [StringLength(100, MinimumLength = 1)]
    [Description("The name of the participant")]
    public required string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [Description("The email address of the participant")]
    public required string Email { get; set; } = string.Empty;

    [Description("The wishlists for this participant")]
    public IEnumerable<Wishlist> Wishlists { get; set; } = [];

    [Description("The assignments where this participant is the sender")]
    public IEnumerable<Assignment> ToAssignments { get; set; } = [];

    [Description("The assignments where this participant is the recipient")]
    public IEnumerable<Assignment> FromAssignments { get; set; } = [];
}

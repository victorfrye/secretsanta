using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace VictorFrye.SecretSanta.Core;

/// <summary>
/// Represents a wishlist for a given participant.
/// </summary>
public record Wishlist
{
    [Required]
    [Description("The unique identifier for the wishlist")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [StringLength(200, MinimumLength = 1)]
    [Description("The name or description of the wishlist")]
    public string Name { get; set; } = string.Empty;

    [Description("The participant who owns this wishlist")]
    public Participant? Participant { get; set; }

    [Description("The gifts in this wishlist")]
    public IEnumerable<Gift> Gifts { get; set; } = [];
}

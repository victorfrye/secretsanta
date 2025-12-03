using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace VictorFrye.SecretSanta.Core;

/// <summary>
/// Represents a gift item on a participant's wishlist.
/// </summary>
public record Gift
{
    [Required]
    [Description("The unique identifier for the gift")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [StringLength(200, MinimumLength = 1)]
    [Description("The name or description of the gift")]
    public string Name { get; set; } = string.Empty;

    [Description("The wishlist that contains this gift")]
    public Wishlist? Wishlist { get; set; }
}

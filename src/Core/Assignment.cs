using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace VictorFrye.SecretSanta.Core;

/// <summary>
/// Represents a Secret Santa assignment where one participant is assigned to give a gift to another.
/// </summary>
public record Assignment
{
    [Required]
    [Description("The unique identifier for this assignment")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    // Navigation properties
    [Description("The participant who is sending the gift")]
    public required Participant? Sender { get; set; }

    [Description("The participant who is receiving the gift")]
    public required Participant? Recipient { get; set; }
}

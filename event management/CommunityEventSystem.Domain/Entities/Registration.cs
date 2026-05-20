using System.ComponentModel.DataAnnotations;

namespace CommunityEventSystem.Domain.Entities;

public class Registration
{
    public int RegistrationId { get; set; }

    [Required]
    public int EventId { get; set; }

    [Required]
    public int ParticipantId { get; set; }

    [Required]
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "Pending";

    public Event? Event { get; set; }

    public Participant? Participant { get; set; }
}

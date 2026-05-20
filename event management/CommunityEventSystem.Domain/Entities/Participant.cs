using System.ComponentModel.DataAnnotations;

namespace CommunityEventSystem.Domain.Entities;

public class Participant
{
    public int ParticipantId { get; set; }

    [MaxLength(450)]
    public string? ApplicationUserId { get; set; }

    [Required]
    [MaxLength(200)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? Phone { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    [Required]
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}

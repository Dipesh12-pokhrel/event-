using System.ComponentModel.DataAnnotations;

namespace CommunityEventSystem.Domain.Entities;

public class Event
{
    public int EventId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime EventDate { get; set; }

    [Required]
    public TimeSpan StartTime { get; set; }

    [Required]
    public TimeSpan EndTime { get; set; }

    [Required]
    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? BannerImage { get; set; }

    [Required]
    public int VenueId { get; set; }

    [Required]
    public int MaxParticipants { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "Draft";

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Venue? Venue { get; set; }

    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();

    public ICollection<EventActivity> EventActivities { get; set; } = new List<EventActivity>();
}

using System.ComponentModel.DataAnnotations;

namespace CommunityEventSystem.Web.Models;

public class EventEditModel
{
    public int EventId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime EventDate { get; set; } = DateTime.UtcNow.Date;

    [Required]
    public TimeSpan StartTime { get; set; } = new(9, 0, 0);

    [Required]
    public TimeSpan EndTime { get; set; } = new(12, 0, 0);

    [Required]
    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? BannerImage { get; set; }

    [Required]
    public int VenueId { get; set; }

    [Required]
    [Range(1, 5000)]
    public int MaxParticipants { get; set; } = 50;

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "Open";

    public List<int> ActivityIds { get; set; } = [];
}

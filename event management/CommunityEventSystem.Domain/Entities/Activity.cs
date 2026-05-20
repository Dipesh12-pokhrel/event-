using System.ComponentModel.DataAnnotations;

namespace CommunityEventSystem.Domain.Entities;

public class Activity
{
    public int ActivityId { get; set; }

    [Required]
    [MaxLength(200)]
    public string ActivityName { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Required]
    public int Duration { get; set; }

    public ICollection<EventActivity> EventActivities { get; set; } = new List<EventActivity>();
}

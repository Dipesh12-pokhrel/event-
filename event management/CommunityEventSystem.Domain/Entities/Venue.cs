using System.ComponentModel.DataAnnotations;

namespace CommunityEventSystem.Domain.Entities;

public class Venue
{
    public int VenueId { get; set; }

    [Required]
    [MaxLength(200)]
    public string VenueName { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;

    [Required]
    public int Capacity { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    public ICollection<Event> Events { get; set; } = new List<Event>();
}

using System.ComponentModel.DataAnnotations;

namespace CommunityEventSystem.Web.Models;

public class VenueEditModel
{
    public int VenueId { get; set; }

    [Required]
    [MaxLength(200)]
    public string VenueName { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;

    [Required]
    [Range(1, 50000)]
    public int Capacity { get; set; } = 100;

    [MaxLength(2000)]
    public string? Description { get; set; }
}

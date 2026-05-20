using System.ComponentModel.DataAnnotations;

namespace CommunityEventSystem.Web.Models;

public class ActivityEditModel
{
    public int ActivityId { get; set; }

    [Required]
    [MaxLength(200)]
    public string ActivityName { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Required]
    [Range(15, 480)]
    public int Duration { get; set; } = 60;
}

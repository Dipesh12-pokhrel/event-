namespace CommunityEventSystem.Domain.Entities;

public class EventActivity
{
    public int EventId { get; set; }
    public Event? Event { get; set; }

    public int ActivityId { get; set; }
    public Activity? Activity { get; set; }
}

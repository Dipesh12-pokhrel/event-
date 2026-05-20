using CommunityEventSystem.Domain.Entities;

namespace CommunityEventSystem.Domain.Repositories;

public interface IEventRepository
{
    Task<IReadOnlyList<Event>> GetUpcomingEventsAsync(string? search, int? venueId, int? activityId, DateTime? date);
    Task<Event?> GetEventDetailAsync(int eventId);
    Task<Event> CreateEventAsync(Event entity, IReadOnlyCollection<int> activityIds);
    Task<Event?> UpdateEventAsync(Event entity, IReadOnlyCollection<int> activityIds);
    Task<bool> DeleteEventAsync(int eventId);
}

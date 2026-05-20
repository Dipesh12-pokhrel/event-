using CommunityEventSystem.Application.DTOs;

namespace CommunityEventSystem.Application.Interfaces;

public interface IEventService
{
    Task<IReadOnlyList<EventDto>> GetUpcomingEventsAsync(string? search, int? venueId, int? activityId, DateTime? date);
    Task<EventDetailDto?> GetEventDetailAsync(int eventId);
    Task<EventDetailDto> CreateEventAsync(EventDetailDto request);
    Task<EventDetailDto?> UpdateEventAsync(int eventId, EventDetailDto request);
    Task<bool> DeleteEventAsync(int eventId);
}

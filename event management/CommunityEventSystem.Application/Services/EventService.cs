using CommunityEventSystem.Application.DTOs;
using CommunityEventSystem.Application.Interfaces;
using CommunityEventSystem.Domain.Entities;
using CommunityEventSystem.Domain.Repositories;

namespace CommunityEventSystem.Application.Services;

public class EventService(IEventRepository repository) : IEventService
{
    public async Task<IReadOnlyList<EventDto>> GetUpcomingEventsAsync(string? search, int? venueId, int? activityId, DateTime? date)
    {
        var events = await repository.GetUpcomingEventsAsync(search, venueId, activityId, date);
        return events.Select(MapEventDto).ToList();
    }

    public async Task<EventDetailDto?> GetEventDetailAsync(int eventId)
    {
        var entity = await repository.GetEventDetailAsync(eventId);
        return entity is null ? null : MapEventDetailDto(entity);
    }

    public async Task<EventDetailDto> CreateEventAsync(EventDetailDto request)
    {
        var entity = new Event
        {
            Title = request.Title,
            Description = request.Description,
            EventDate = request.EventDate,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Category = request.Category,
            BannerImage = request.BannerImage,
            VenueId = request.VenueId,
            MaxParticipants = request.MaxParticipants,
            Status = request.Status,
            CreatedAt = DateTime.UtcNow
        };

        var result = await repository.CreateEventAsync(entity, request.Activities.Select(a => a.ActivityId).ToList());
        return MapEventDetailDto(result);
    }

    public async Task<EventDetailDto?> UpdateEventAsync(int eventId, EventDetailDto request)
    {
        var entity = await repository.GetEventDetailAsync(eventId);
        if (entity is null)
        {
            return null;
        }

        entity.Title = request.Title;
        entity.Description = request.Description;
        entity.EventDate = request.EventDate;
        entity.StartTime = request.StartTime;
        entity.EndTime = request.EndTime;
        entity.Category = request.Category;
        entity.BannerImage = request.BannerImage;
        entity.VenueId = request.VenueId;
        entity.MaxParticipants = request.MaxParticipants;
        entity.Status = request.Status;

        var updated = await repository.UpdateEventAsync(entity, request.Activities.Select(a => a.ActivityId).ToList());
        return updated is null ? null : MapEventDetailDto(updated);
    }

    public Task<bool> DeleteEventAsync(int eventId) => repository.DeleteEventAsync(eventId);

    private static EventDto MapEventDto(Event entity) => new(
        entity.EventId,
        entity.Title,
        entity.Description,
        entity.EventDate,
        entity.StartTime,
        entity.EndTime,
        entity.Category,
        entity.BannerImage,
        entity.VenueId,
        entity.Venue?.VenueName ?? string.Empty,
        entity.MaxParticipants,
        entity.Status,
        entity.CreatedAt);

    private static EventDetailDto MapEventDetailDto(Event entity) => new(
        entity.EventId,
        entity.Title,
        entity.Description,
        entity.EventDate,
        entity.StartTime,
        entity.EndTime,
        entity.Category,
        entity.BannerImage,
        entity.VenueId,
        entity.Venue?.VenueName ?? string.Empty,
        entity.MaxParticipants,
        entity.Status,
        entity.CreatedAt,
        entity.EventActivities.Select(ea => new ActivityDto(
            ea.ActivityId,
            ea.Activity?.ActivityName ?? string.Empty,
            ea.Activity?.Description,
            ea.Activity?.Duration ?? 0)).ToList());
}

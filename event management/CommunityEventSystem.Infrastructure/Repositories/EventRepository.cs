using CommunityEventSystem.Domain.Entities;
using CommunityEventSystem.Domain.Repositories;
using CommunityEventSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventSystem.Infrastructure.Repositories;

public class EventRepository(ApplicationDbContext context) : IEventRepository
{
    public async Task<IReadOnlyList<Event>> GetUpcomingEventsAsync(string? search, int? venueId, int? activityId, DateTime? date)
    {
        var query = context.Events
            .AsNoTracking()
            .Include(e => e.Venue)
            .Include(e => e.EventActivities)
            .ThenInclude(ea => ea.Activity)
            .Where(e => e.EventDate >= DateTime.UtcNow.Date);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(e => e.Title.Contains(search) || e.Description.Contains(search));
        }

        if (venueId.HasValue)
        {
            query = query.Where(e => e.VenueId == venueId.Value);
        }

        if (activityId.HasValue)
        {
            query = query.Where(e => e.EventActivities.Any(ea => ea.ActivityId == activityId.Value));
        }

        if (date.HasValue)
        {
            query = query.Where(e => e.EventDate.Date == date.Value.Date);
        }

        return await query.OrderBy(e => e.EventDate).ToListAsync();
    }

    public Task<Event?> GetEventDetailAsync(int eventId)
    {
        return context.Events
            .Include(e => e.Venue)
            .Include(e => e.EventActivities)
            .ThenInclude(ea => ea.Activity)
            .FirstOrDefaultAsync(e => e.EventId == eventId);
    }

    public async Task<Event> CreateEventAsync(Event entity, IReadOnlyCollection<int> activityIds)
    {
        await context.Events.AddAsync(entity);
        await context.SaveChangesAsync();

        await UpdateActivitiesAsync(entity.EventId, activityIds);
        return await GetEventDetailAsync(entity.EventId) ?? entity;
    }

    public async Task<Event?> UpdateEventAsync(Event entity, IReadOnlyCollection<int> activityIds)
    {
        context.Events.Update(entity);
        await context.SaveChangesAsync();

        await UpdateActivitiesAsync(entity.EventId, activityIds);
        return await GetEventDetailAsync(entity.EventId);
    }

    public async Task<bool> DeleteEventAsync(int eventId)
    {
        var entity = await context.Events.FindAsync(eventId);
        if (entity is null)
        {
            return false;
        }

        context.Events.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    private async Task UpdateActivitiesAsync(int eventId, IReadOnlyCollection<int> activityIds)
    {
        var existing = await context.EventActivities.Where(ea => ea.EventId == eventId).ToListAsync();
        if (existing.Count > 0)
        {
            context.EventActivities.RemoveRange(existing);
        }

        if (activityIds.Count > 0)
        {
            var newLinks = activityIds.Select(id => new EventActivity { EventId = eventId, ActivityId = id });
            await context.EventActivities.AddRangeAsync(newLinks);
        }

        await context.SaveChangesAsync();
    }
}

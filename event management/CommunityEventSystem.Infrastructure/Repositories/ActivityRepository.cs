using CommunityEventSystem.Domain.Entities;
using CommunityEventSystem.Domain.Repositories;
using CommunityEventSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventSystem.Infrastructure.Repositories;

public class ActivityRepository(ApplicationDbContext context) : IActivityRepository
{
    public async Task<IReadOnlyList<Activity>> GetActivitiesAsync(string? search)
    {
        var query = context.Activities.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(a => a.ActivityName.Contains(search) || (a.Description != null && a.Description.Contains(search)));
        }

        return await query.OrderBy(a => a.ActivityName).ToListAsync();
    }

    public Task<Activity?> GetActivityAsync(int activityId) => context.Activities.FindAsync(activityId).AsTask();

    public async Task<Activity> CreateActivityAsync(Activity entity)
    {
        await context.Activities.AddAsync(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task<Activity?> UpdateActivityAsync(Activity entity)
    {
        if (!await context.Activities.AnyAsync(a => a.ActivityId == entity.ActivityId))
        {
            return null;
        }

        context.Activities.Update(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteActivityAsync(int activityId)
    {
        var entity = await context.Activities.FindAsync(activityId);
        if (entity is null)
        {
            return false;
        }

        context.Activities.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }
}

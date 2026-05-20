using CommunityEventSystem.Application.DTOs;
using CommunityEventSystem.Application.Interfaces;
using CommunityEventSystem.Domain.Entities;
using CommunityEventSystem.Domain.Repositories;

namespace CommunityEventSystem.Application.Services;

public class ActivityService(IActivityRepository repository) : IActivityService
{
    public async Task<IReadOnlyList<ActivityDto>> GetActivitiesAsync(string? search)
    {
        var activities = await repository.GetActivitiesAsync(search);
        return activities.Select(MapActivityDto).ToList();
    }

    public async Task<ActivityDto?> GetActivityAsync(int activityId)
    {
        var entity = await repository.GetActivityAsync(activityId);
        return entity is null ? null : MapActivityDto(entity);
    }

    public async Task<ActivityDto> CreateActivityAsync(ActivityDto request)
    {
        var entity = new Activity
        {
            ActivityName = request.ActivityName,
            Description = request.Description,
            Duration = request.Duration
        };

        var created = await repository.CreateActivityAsync(entity);
        return MapActivityDto(created);
    }

    public async Task<ActivityDto?> UpdateActivityAsync(int activityId, ActivityDto request)
    {
        var entity = await repository.GetActivityAsync(activityId);
        if (entity is null)
        {
            return null;
        }

        entity.ActivityName = request.ActivityName;
        entity.Description = request.Description;
        entity.Duration = request.Duration;

        var updated = await repository.UpdateActivityAsync(entity);
        return updated is null ? null : MapActivityDto(updated);
    }

    public Task<bool> DeleteActivityAsync(int activityId) => repository.DeleteActivityAsync(activityId);

    private static ActivityDto MapActivityDto(Activity entity) => new(
        entity.ActivityId,
        entity.ActivityName,
        entity.Description,
        entity.Duration);
}

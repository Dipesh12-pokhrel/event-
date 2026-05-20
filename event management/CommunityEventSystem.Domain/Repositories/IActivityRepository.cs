using CommunityEventSystem.Domain.Entities;

namespace CommunityEventSystem.Domain.Repositories;

public interface IActivityRepository
{
    Task<IReadOnlyList<Activity>> GetActivitiesAsync(string? search);
    Task<Activity?> GetActivityAsync(int activityId);
    Task<Activity> CreateActivityAsync(Activity entity);
    Task<Activity?> UpdateActivityAsync(Activity entity);
    Task<bool> DeleteActivityAsync(int activityId);
}

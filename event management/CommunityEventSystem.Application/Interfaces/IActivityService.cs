using CommunityEventSystem.Application.DTOs;

namespace CommunityEventSystem.Application.Interfaces;

public interface IActivityService
{
    Task<IReadOnlyList<ActivityDto>> GetActivitiesAsync(string? search);
    Task<ActivityDto?> GetActivityAsync(int activityId);
    Task<ActivityDto> CreateActivityAsync(ActivityDto request);
    Task<ActivityDto?> UpdateActivityAsync(int activityId, ActivityDto request);
    Task<bool> DeleteActivityAsync(int activityId);
}

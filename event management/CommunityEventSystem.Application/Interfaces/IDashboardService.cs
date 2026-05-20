namespace CommunityEventSystem.Application.Interfaces;

public interface IDashboardService
{
    Task<int> GetTotalEventsAsync();
    Task<int> GetTotalRegistrationsAsync();
    Task<int> GetTotalParticipantsAsync();
    Task<int> GetUpcomingEventsAsync();
    Task<IReadOnlyDictionary<string, int>> GetRegistrationsByStatusAsync();
}

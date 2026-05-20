namespace CommunityEventSystem.Domain.Repositories;

public interface IDashboardRepository
{
    Task<int> GetTotalEventsAsync();
    Task<int> GetTotalRegistrationsAsync();
    Task<int> GetTotalParticipantsAsync();
    Task<int> GetUpcomingEventsAsync();
    Task<IReadOnlyDictionary<string, int>> GetRegistrationsByStatusAsync();
}

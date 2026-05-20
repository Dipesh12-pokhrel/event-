using CommunityEventSystem.Application.Interfaces;
using CommunityEventSystem.Domain.Repositories;

namespace CommunityEventSystem.Application.Services;

public class DashboardService(IDashboardRepository repository) : IDashboardService
{
    public Task<int> GetTotalEventsAsync() => repository.GetTotalEventsAsync();

    public Task<int> GetTotalRegistrationsAsync() => repository.GetTotalRegistrationsAsync();

    public Task<int> GetTotalParticipantsAsync() => repository.GetTotalParticipantsAsync();

    public Task<int> GetUpcomingEventsAsync() => repository.GetUpcomingEventsAsync();

    public Task<IReadOnlyDictionary<string, int>> GetRegistrationsByStatusAsync() => repository.GetRegistrationsByStatusAsync();
}

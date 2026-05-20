using CommunityEventSystem.Domain.Repositories;
using CommunityEventSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventSystem.Infrastructure.Repositories;

public class DashboardRepository(ApplicationDbContext context) : IDashboardRepository
{
    public Task<int> GetTotalEventsAsync() => context.Events.CountAsync();

    public Task<int> GetTotalRegistrationsAsync() => context.Registrations.CountAsync();

    public Task<int> GetTotalParticipantsAsync() => context.Participants.CountAsync();

    public Task<int> GetUpcomingEventsAsync() => context.Events.CountAsync(e => e.EventDate >= DateTime.UtcNow.Date);

    public async Task<IReadOnlyDictionary<string, int>> GetRegistrationsByStatusAsync()
    {
        return await context.Registrations
            .GroupBy(r => r.Status)
            .Select(group => new { group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.Key, item => item.Count);
    }
}

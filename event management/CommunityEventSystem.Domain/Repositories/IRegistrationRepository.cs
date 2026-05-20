using CommunityEventSystem.Domain.Entities;

namespace CommunityEventSystem.Domain.Repositories;

public interface IRegistrationRepository
{
    Task<IReadOnlyList<Registration>> GetRegistrationsAsync(int? eventId, int? participantId);
    Task<bool> ExistsAsync(int eventId, int participantId);
    Task<int> CountByEventAsync(int eventId);
    Task<Registration?> CreateRegistrationAsync(Registration entity);
    Task<bool> DeleteRegistrationAsync(int registrationId);
    Task<bool> UpdateRegistrationStatusAsync(int registrationId, string status);
}

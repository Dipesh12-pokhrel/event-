using CommunityEventSystem.Application.DTOs;

namespace CommunityEventSystem.Application.Interfaces;

public interface IRegistrationService
{
    Task<IReadOnlyList<RegistrationDto>> GetRegistrationsAsync(int? eventId, int? participantId);
    Task<RegistrationResultDto> RegisterForEventAsync(string userId, string email, string fullName, int eventId);
    Task<IReadOnlyList<RegistrationDto>> GetUserRegistrationsAsync(string userId);
    Task<IReadOnlyList<RegistrationDto>> GetEventRegistrationsAsync(int eventId);
    Task<bool> CancelRegistrationAsync(int registrationId, string userId);
    Task<bool> UpdateRegistrationStatusAsync(int registrationId, string status);
}

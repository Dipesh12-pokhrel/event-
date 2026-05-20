using CommunityEventSystem.Application.DTOs;
using CommunityEventSystem.Application.Interfaces;
using CommunityEventSystem.Domain.Entities;
using CommunityEventSystem.Domain.Repositories;

namespace CommunityEventSystem.Application.Services;

public class RegistrationService(IRegistrationRepository repository, IEventRepository eventRepository, IParticipantRepository participantRepository) : IRegistrationService
{
    public async Task<IReadOnlyList<RegistrationDto>> GetRegistrationsAsync(int? eventId, int? participantId)
    {
        var registrations = await repository.GetRegistrationsAsync(eventId, participantId);
        return registrations.Select(MapRegistrationDto).ToList();
    }

    public async Task<RegistrationResultDto> RegisterForEventAsync(string userId, string email, string fullName, int eventId)
    {
        var ev = await eventRepository.GetEventDetailAsync(eventId);
        if (ev is null)
        {
            return new RegistrationResultDto(false, "Event not found.", null);
        }

        var participant = await participantRepository.GetParticipantByUserIdAsync(userId);
        if (participant is null)
        {
            participant = await participantRepository.CreateParticipantAsync(new Participant
            {
                ApplicationUserId = userId,
                Email = email,
                FullName = string.IsNullOrWhiteSpace(fullName) ? "Community Member" : fullName,
                RegisteredAt = DateTime.UtcNow
            });
        }

        var alreadyRegistered = await repository.ExistsAsync(eventId, participant.ParticipantId);
        if (alreadyRegistered)
        {
            return new RegistrationResultDto(false, "You are already registered for this event.", null);
        }

        var registrationCount = await repository.CountByEventAsync(eventId);
        if (registrationCount >= ev.MaxParticipants)
        {
            return new RegistrationResultDto(false, "Event is full.", null);
        }

        var entity = new Registration
        {
            EventId = eventId,
            ParticipantId = participant.ParticipantId,
            RegistrationDate = DateTime.UtcNow,
            Status = "Pending"
        };

        var created = await repository.CreateRegistrationAsync(entity);
        return created is null
            ? new RegistrationResultDto(false, "Unable to register for the event.", null)
            : new RegistrationResultDto(true, "Registered successfully.", MapRegistrationDto(created));
    }

    public async Task<IReadOnlyList<RegistrationDto>> GetUserRegistrationsAsync(string userId)
    {
        var participant = await participantRepository.GetParticipantByUserIdAsync(userId);
        if (participant is null)
        {
            return [];
        }

        var registrations = await repository.GetRegistrationsAsync(null, participant.ParticipantId);
        return registrations.Select(MapRegistrationDto).ToList();
    }

    public async Task<IReadOnlyList<RegistrationDto>> GetEventRegistrationsAsync(int eventId)
    {
        var registrations = await repository.GetRegistrationsAsync(eventId, null);
        return registrations.Select(MapRegistrationDto).ToList();
    }

    public async Task<bool> CancelRegistrationAsync(int registrationId, string userId)
    {
        var participant = await participantRepository.GetParticipantByUserIdAsync(userId);
        if (participant is null)
        {
            return false;
        }

        var registrations = await repository.GetRegistrationsAsync(null, participant.ParticipantId);
        var target = registrations.FirstOrDefault(r => r.RegistrationId == registrationId);
        if (target is null)
        {
            return false;
        }

        return await repository.DeleteRegistrationAsync(registrationId);
    }

    public Task<bool> UpdateRegistrationStatusAsync(int registrationId, string status) => repository.UpdateRegistrationStatusAsync(registrationId, status);

    private static RegistrationDto MapRegistrationDto(Registration entity) => new(
        entity.RegistrationId,
        entity.EventId,
        entity.Event?.Title ?? string.Empty,
        entity.ParticipantId,
        entity.Participant?.FullName ?? string.Empty,
        entity.RegistrationDate,
        entity.Status);
}

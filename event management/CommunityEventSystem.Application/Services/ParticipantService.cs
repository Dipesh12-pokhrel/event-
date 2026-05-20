using CommunityEventSystem.Application.DTOs;
using CommunityEventSystem.Application.Interfaces;
using CommunityEventSystem.Domain.Entities;
using CommunityEventSystem.Domain.Repositories;

namespace CommunityEventSystem.Application.Services;

public class ParticipantService(IParticipantRepository repository) : IParticipantService
{
    public async Task<IReadOnlyList<ParticipantDto>> GetParticipantsAsync(string? search)
    {
        var participants = await repository.GetParticipantsAsync(search);
        return participants.Select(MapParticipantDto).ToList();
    }

    public async Task<ParticipantDto?> GetParticipantAsync(int participantId)
    {
        var entity = await repository.GetParticipantAsync(participantId);
        return entity is null ? null : MapParticipantDto(entity);
    }

    public async Task<ParticipantDto> CreateParticipantAsync(ParticipantDto request)
    {
        var entity = new Participant
        {
            FullName = request.FullName,
            Email = request.Email,
            Phone = request.Phone,
            Address = request.Address,
            RegisteredAt = DateTime.UtcNow
        };

        var created = await repository.CreateParticipantAsync(entity);
        return MapParticipantDto(created);
    }

    public async Task<ParticipantDto?> UpdateParticipantAsync(int participantId, ParticipantDto request)
    {
        var entity = await repository.GetParticipantAsync(participantId);
        if (entity is null)
        {
            return null;
        }

        entity.FullName = request.FullName;
        entity.Email = request.Email;
        entity.Phone = request.Phone;
        entity.Address = request.Address;

        var updated = await repository.UpdateParticipantAsync(entity);
        return updated is null ? null : MapParticipantDto(updated);
    }

    public Task<bool> DeleteParticipantAsync(int participantId) => repository.DeleteParticipantAsync(participantId);

    private static ParticipantDto MapParticipantDto(Participant entity) => new(
        entity.ParticipantId,
        entity.FullName,
        entity.Email,
        entity.Phone,
        entity.Address,
        entity.RegisteredAt);
}

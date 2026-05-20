using CommunityEventSystem.Application.DTOs;

namespace CommunityEventSystem.Application.Interfaces;

public interface IParticipantService
{
    Task<IReadOnlyList<ParticipantDto>> GetParticipantsAsync(string? search);
    Task<ParticipantDto?> GetParticipantAsync(int participantId);
    Task<ParticipantDto> CreateParticipantAsync(ParticipantDto request);
    Task<ParticipantDto?> UpdateParticipantAsync(int participantId, ParticipantDto request);
    Task<bool> DeleteParticipantAsync(int participantId);
}

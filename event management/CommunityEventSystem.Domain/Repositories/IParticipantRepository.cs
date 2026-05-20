using CommunityEventSystem.Domain.Entities;

namespace CommunityEventSystem.Domain.Repositories;

public interface IParticipantRepository
{
    Task<IReadOnlyList<Participant>> GetParticipantsAsync(string? search);
    Task<Participant?> GetParticipantAsync(int participantId);
    Task<Participant?> GetParticipantByUserIdAsync(string userId);
    Task<Participant> CreateParticipantAsync(Participant entity);
    Task<Participant?> UpdateParticipantAsync(Participant entity);
    Task<bool> DeleteParticipantAsync(int participantId);
}

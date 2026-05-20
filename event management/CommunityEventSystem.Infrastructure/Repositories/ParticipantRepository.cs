using CommunityEventSystem.Domain.Entities;
using CommunityEventSystem.Domain.Repositories;
using CommunityEventSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventSystem.Infrastructure.Repositories;

public class ParticipantRepository(ApplicationDbContext context) : IParticipantRepository
{
    public async Task<IReadOnlyList<Participant>> GetParticipantsAsync(string? search)
    {
        var query = context.Participants.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.FullName.Contains(search) || p.Email.Contains(search));
        }

        return await query.OrderBy(p => p.FullName).ToListAsync();
    }

    public Task<Participant?> GetParticipantAsync(int participantId) => context.Participants.FindAsync(participantId).AsTask();

    public Task<Participant?> GetParticipantByUserIdAsync(string userId)
    {
        return context.Participants.FirstOrDefaultAsync(p => p.ApplicationUserId == userId);
    }

    public async Task<Participant> CreateParticipantAsync(Participant entity)
    {
        await context.Participants.AddAsync(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task<Participant?> UpdateParticipantAsync(Participant entity)
    {
        if (!await context.Participants.AnyAsync(p => p.ParticipantId == entity.ParticipantId))
        {
            return null;
        }

        context.Participants.Update(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteParticipantAsync(int participantId)
    {
        var entity = await context.Participants.FindAsync(participantId);
        if (entity is null)
        {
            return false;
        }

        context.Participants.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }
}

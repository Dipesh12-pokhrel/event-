using CommunityEventSystem.Domain.Entities;
using CommunityEventSystem.Domain.Repositories;
using CommunityEventSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventSystem.Infrastructure.Repositories;

public class RegistrationRepository(ApplicationDbContext context) : IRegistrationRepository
{
    public async Task<IReadOnlyList<Registration>> GetRegistrationsAsync(int? eventId, int? participantId)
    {
        var query = context.Registrations
            .AsNoTracking()
            .Include(r => r.Event)
            .Include(r => r.Participant)
            .AsQueryable();

        if (eventId.HasValue)
        {
            query = query.Where(r => r.EventId == eventId.Value);
        }

        if (participantId.HasValue)
        {
            query = query.Where(r => r.ParticipantId == participantId.Value);
        }

        return await query.OrderByDescending(r => r.RegistrationDate).ToListAsync();
    }

    public Task<bool> ExistsAsync(int eventId, int participantId)
    {
        return context.Registrations.AnyAsync(r => r.EventId == eventId && r.ParticipantId == participantId);
    }

    public Task<int> CountByEventAsync(int eventId)
    {
        return context.Registrations.CountAsync(r => r.EventId == eventId);
    }

    public async Task<Registration?> CreateRegistrationAsync(Registration entity)
    {
        await context.Registrations.AddAsync(entity);
        await context.SaveChangesAsync();
        return await context.Registrations
            .AsNoTracking()
            .Include(r => r.Event)
            .Include(r => r.Participant)
            .FirstOrDefaultAsync(r => r.RegistrationId == entity.RegistrationId);
    }

    public async Task<bool> DeleteRegistrationAsync(int registrationId)
    {
        var entity = await context.Registrations.FindAsync(registrationId);
        if (entity is null)
        {
            return false;
        }

        context.Registrations.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateRegistrationStatusAsync(int registrationId, string status)
    {
        var entity = await context.Registrations.FindAsync(registrationId);
        if (entity is null)
        {
            return false;
        }

        entity.Status = status;
        await context.SaveChangesAsync();
        return true;
    }
}

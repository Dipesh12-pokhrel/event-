using CommunityEventSystem.Domain.Entities;
using CommunityEventSystem.Domain.Repositories;
using CommunityEventSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventSystem.Infrastructure.Repositories;

public class VenueRepository(ApplicationDbContext context) : IVenueRepository
{
    public async Task<IReadOnlyList<Venue>> GetVenuesAsync(string? search)
    {
        var query = context.Venues.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(v => v.VenueName.Contains(search) || v.Address.Contains(search));
        }

        return await query.OrderBy(v => v.VenueName).ToListAsync();
    }

    public Task<Venue?> GetVenueAsync(int venueId) => context.Venues.FindAsync(venueId).AsTask();

    public async Task<Venue> CreateVenueAsync(Venue entity)
    {
        await context.Venues.AddAsync(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task<Venue?> UpdateVenueAsync(Venue entity)
    {
        if (!await context.Venues.AnyAsync(v => v.VenueId == entity.VenueId))
        {
            return null;
        }

        context.Venues.Update(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteVenueAsync(int venueId)
    {
        var entity = await context.Venues.FindAsync(venueId);
        if (entity is null)
        {
            return false;
        }

        context.Venues.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }
}

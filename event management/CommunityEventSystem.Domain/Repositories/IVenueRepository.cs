using CommunityEventSystem.Domain.Entities;

namespace CommunityEventSystem.Domain.Repositories;

public interface IVenueRepository
{
    Task<IReadOnlyList<Venue>> GetVenuesAsync(string? search);
    Task<Venue?> GetVenueAsync(int venueId);
    Task<Venue> CreateVenueAsync(Venue entity);
    Task<Venue?> UpdateVenueAsync(Venue entity);
    Task<bool> DeleteVenueAsync(int venueId);
}

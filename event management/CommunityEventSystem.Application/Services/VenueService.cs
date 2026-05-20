using CommunityEventSystem.Application.DTOs;
using CommunityEventSystem.Application.Interfaces;
using CommunityEventSystem.Domain.Entities;
using CommunityEventSystem.Domain.Repositories;

namespace CommunityEventSystem.Application.Services;

public class VenueService(IVenueRepository repository) : IVenueService
{
    public async Task<IReadOnlyList<VenueDto>> GetVenuesAsync(string? search)
    {
        var venues = await repository.GetVenuesAsync(search);
        return venues.Select(MapVenueDto).ToList();
    }

    public async Task<VenueDto?> GetVenueAsync(int venueId)
    {
        var entity = await repository.GetVenueAsync(venueId);
        return entity is null ? null : MapVenueDto(entity);
    }

    public async Task<VenueDto> CreateVenueAsync(VenueDto request)
    {
        var entity = new Venue
        {
            VenueName = request.VenueName,
            Address = request.Address,
            Capacity = request.Capacity,
            Description = request.Description
        };

        var created = await repository.CreateVenueAsync(entity);
        return MapVenueDto(created);
    }

    public async Task<VenueDto?> UpdateVenueAsync(int venueId, VenueDto request)
    {
        var entity = await repository.GetVenueAsync(venueId);
        if (entity is null)
        {
            return null;
        }

        entity.VenueName = request.VenueName;
        entity.Address = request.Address;
        entity.Capacity = request.Capacity;
        entity.Description = request.Description;

        var updated = await repository.UpdateVenueAsync(entity);
        return updated is null ? null : MapVenueDto(updated);
    }

    public Task<bool> DeleteVenueAsync(int venueId) => repository.DeleteVenueAsync(venueId);

    private static VenueDto MapVenueDto(Venue entity) => new(
        entity.VenueId,
        entity.VenueName,
        entity.Address,
        entity.Capacity,
        entity.Description);
}

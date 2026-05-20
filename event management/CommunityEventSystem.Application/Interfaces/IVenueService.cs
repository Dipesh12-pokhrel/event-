using CommunityEventSystem.Application.DTOs;

namespace CommunityEventSystem.Application.Interfaces;

public interface IVenueService
{
    Task<IReadOnlyList<VenueDto>> GetVenuesAsync(string? search);
    Task<VenueDto?> GetVenueAsync(int venueId);
    Task<VenueDto> CreateVenueAsync(VenueDto request);
    Task<VenueDto?> UpdateVenueAsync(int venueId, VenueDto request);
    Task<bool> DeleteVenueAsync(int venueId);
}

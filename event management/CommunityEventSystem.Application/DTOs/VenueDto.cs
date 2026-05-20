namespace CommunityEventSystem.Application.DTOs;

public record VenueDto(int VenueId, string VenueName, string Address, int Capacity, string? Description);

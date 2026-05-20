namespace CommunityEventSystem.Application.DTOs;

public record EventDetailDto(
    int EventId,
    string Title,
    string Description,
    DateTime EventDate,
    TimeSpan StartTime,
    TimeSpan EndTime,
    string Category,
    string? BannerImage,
    int VenueId,
    string VenueName,
    int MaxParticipants,
    string Status,
    DateTime CreatedAt,
    IReadOnlyCollection<ActivityDto> Activities);

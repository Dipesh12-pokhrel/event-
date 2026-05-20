namespace CommunityEventSystem.Application.DTOs;

public record ActivityDto(int ActivityId, string ActivityName, string? Description, int Duration);

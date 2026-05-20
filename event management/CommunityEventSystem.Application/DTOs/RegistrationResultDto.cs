namespace CommunityEventSystem.Application.DTOs;

public record RegistrationResultDto(bool Success, string Message, RegistrationDto? Registration);

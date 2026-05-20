using System;

namespace CommunityEventSystem.Application.DTOs;

public record ParticipantDto(int ParticipantId, string FullName, string Email, string? Phone, string? Address, DateTime RegisteredAt);

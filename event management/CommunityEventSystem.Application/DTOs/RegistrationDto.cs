using System;

namespace CommunityEventSystem.Application.DTOs;

public record RegistrationDto(
    int RegistrationId,
    int EventId,
    string EventTitle,
    int ParticipantId,
    string ParticipantName,
    DateTime RegistrationDate,
    string Status);

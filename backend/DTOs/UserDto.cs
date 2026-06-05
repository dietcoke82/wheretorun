namespace WhereToRun.Api.DTOs;

public record UserUpsertDto(string Name, string Email);

public record UserResponseDto(
    Guid Id,
    string Name,
    string Email,
    string? ProfileImageUrl,
    DateTime CreatedAt
);

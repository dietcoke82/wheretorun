namespace WhereToRun.Api.DTOs;

public record CourseCreateDto(
    string Name,
    string? Description,
    bool IsPublic,
    double DistanceMeters,
    List<CoordinateDto> Waypoints
);

public record CourseUpdateDto(
    string? Name,
    string? Description,
    bool? IsPublic
);

public record CourseResponseDto(
    Guid Id,
    Guid UserId,
    string AuthorName,
    string Name,
    string? Description,
    bool IsPublic,
    double DistanceMeters,
    List<CoordinateDto> Waypoints,
    DateTime CreatedAt
);

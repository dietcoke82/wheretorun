namespace WhereToRun.Api.DTOs;

public record RunStartDto(Guid CourseId);

public record RunFinishDto(
    List<CoordinateDto> ActualPath,
    double DistanceMeters
);

public record RunResponseDto(
    Guid Id,
    Guid CourseId,
    string CourseName,
    DateTime StartedAt,
    DateTime? FinishedAt,
    int DurationSeconds,
    double DistanceMeters,
    List<CoordinateDto>? ActualPath
);

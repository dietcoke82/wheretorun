using NetTopologySuite.Geometries;

namespace WhereToRun.Api.Models;

public class Course
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsPublic { get; set; } = false;
    public double DistanceMeters { get; set; }

    // PostGIS LineString — waypoint들의 순서있는 좌표 목록
    public LineString? Path { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public ICollection<RunRecord> RunRecords { get; set; } = [];
}

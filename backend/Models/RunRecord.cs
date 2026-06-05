using NetTopologySuite.Geometries;

namespace WhereToRun.Api.Models;

public class RunRecord
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid CourseId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public int DurationSeconds { get; set; }
    public double DistanceMeters { get; set; }

    // 실제 달린 GPS 궤적
    public LineString? ActualPath { get; set; }

    public User User { get; set; } = null!;
    public Course Course { get; set; } = null!;
}

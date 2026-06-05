using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using WhereToRun.Api.Data;
using WhereToRun.Api.DTOs;
using WhereToRun.Api.Models;

namespace WhereToRun.Api.Controllers;

[Authorize]
public class RunsController(AppDbContext db) : ApiControllerBase(db)
{
    private static readonly GeometryFactory GeoFactory =
        new GeometryFactory(new PrecisionModel(), 4326);

    // 달리기 시작
    [HttpPost]
    public async Task<ActionResult<RunResponseDto>> Start([FromBody] RunStartDto dto)
    {
        var user = await GetCurrentUserAsync();
        if (user is null) return Unauthorized();

        var course = await Db.Courses.FirstOrDefaultAsync(c => c.Id == dto.CourseId);
        if (course is null) return NotFound("코스를 찾을 수 없습니다.");
        if (!course.IsPublic && course.UserId != user.Id) return Forbid();

        var run = new RunRecord
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            CourseId = dto.CourseId,
            StartedAt = DateTime.UtcNow
        };

        Db.RunRecords.Add(run);
        await Db.SaveChangesAsync();

        run.Course = course;
        return Ok(ToDto(run));
    }

    // 달리기 완료
    [HttpPut("{id:guid}/finish")]
    public async Task<ActionResult<RunResponseDto>> Finish(Guid id, [FromBody] RunFinishDto dto)
    {
        var user = await GetCurrentUserAsync();
        if (user is null) return Unauthorized();

        var run = await Db.RunRecords
            .Include(r => r.Course)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (run is null) return NotFound();
        if (run.UserId != user.Id) return Forbid();
        if (run.FinishedAt is not null) return BadRequest("이미 완료된 기록입니다.");

        run.FinishedAt = DateTime.UtcNow;
        run.DurationSeconds = (int)(run.FinishedAt.Value - run.StartedAt).TotalSeconds;
        run.DistanceMeters = dto.DistanceMeters;
        run.ActualPath = ToLineString(dto.ActualPath);

        await Db.SaveChangesAsync();
        return Ok(ToDto(run));
    }

    // 내 달리기 기록 목록
    [HttpGet("my")]
    public async Task<ActionResult<List<RunResponseDto>>> GetMy(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var user = await GetCurrentUserAsync();
        if (user is null) return Unauthorized();

        var runs = await Db.RunRecords
            .Include(r => r.Course)
            .Where(r => r.UserId == user.Id)
            .OrderByDescending(r => r.StartedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(runs.Select(ToDto));
    }

    // 기록 상세
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RunResponseDto>> Get(Guid id)
    {
        var user = await GetCurrentUserAsync();
        if (user is null) return Unauthorized();

        var run = await Db.RunRecords
            .Include(r => r.Course)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (run is null) return NotFound();
        if (run.UserId != user.Id) return Forbid();

        return Ok(ToDto(run));
    }

    private LineString ToLineString(List<CoordinateDto> points)
    {
        var coords = points
            .Select(p => new Coordinate(p.Lng, p.Lat))
            .ToArray();
        return GeoFactory.CreateLineString(coords);
    }

    private static List<CoordinateDto>? ToPoints(LineString? line) =>
        line?.Coordinates.Select(c => new CoordinateDto(c.Y, c.X)).ToList();

    private static RunResponseDto ToDto(RunRecord r) =>
        new(r.Id, r.CourseId, r.Course.Name, r.StartedAt, r.FinishedAt,
            r.DurationSeconds, r.DistanceMeters, ToPoints(r.ActualPath));
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using WhereToRun.Api.Data;
using WhereToRun.Api.DTOs;
using WhereToRun.Api.Models;

namespace WhereToRun.Api.Controllers;

[Authorize]
public class CoursesController(AppDbContext db) : ApiControllerBase(db)
{
    private static readonly GeometryFactory GeoFactory =
        new GeometryFactory(new PrecisionModel(), 4326);

    // 공개 코스 목록 (페이지네이션)
    [AllowAnonymous]
    [HttpGet("public")]
    public async Task<ActionResult<List<CourseResponseDto>>> GetPublic(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var courses = await Db.Courses
            .Include(c => c.User)
            .Where(c => c.IsPublic)
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(courses.Select(ToDto));
    }

    // 내 코스 목록
    [HttpGet("my")]
    public async Task<ActionResult<List<CourseResponseDto>>> GetMy()
    {
        var user = await GetCurrentUserAsync();
        if (user is null) return Unauthorized();

        var courses = await Db.Courses
            .Include(c => c.User)
            .Where(c => c.UserId == user.Id)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return Ok(courses.Select(ToDto));
    }

    // 코스 상세
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CourseResponseDto>> Get(Guid id)
    {
        var user = await GetCurrentUserAsync();
        if (user is null) return Unauthorized();

        var course = await Db.Courses
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course is null) return NotFound();
        if (!course.IsPublic && course.UserId != user.Id) return Forbid();

        return Ok(ToDto(course));
    }

    // 코스 생성
    [HttpPost]
    public async Task<ActionResult<CourseResponseDto>> Create([FromBody] CourseCreateDto dto)
    {
        var user = await GetCurrentUserAsync();
        if (user is null) return Unauthorized();

        if (dto.Waypoints.Count < 2)
            return BadRequest("코스는 최소 2개 이상의 waypoint가 필요합니다.");

        var course = new Course
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Name = dto.Name,
            Description = dto.Description,
            IsPublic = dto.IsPublic,
            Path = ToLineString(dto.Waypoints),
            DistanceMeters = dto.DistanceMeters
        };

        Db.Courses.Add(course);
        await Db.SaveChangesAsync();

        course.User = user;
        return CreatedAtAction(nameof(Get), new { id = course.Id }, ToDto(course));
    }

    // 코스 수정
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CourseResponseDto>> Update(Guid id, [FromBody] CourseUpdateDto dto)
    {
        var user = await GetCurrentUserAsync();
        if (user is null) return Unauthorized();

        var course = await Db.Courses.Include(c => c.User).FirstOrDefaultAsync(c => c.Id == id);
        if (course is null) return NotFound();
        if (course.UserId != user.Id) return Forbid();

        if (dto.Name is not null) course.Name = dto.Name;
        if (dto.Description is not null) course.Description = dto.Description;
        if (dto.IsPublic is not null) course.IsPublic = dto.IsPublic.Value;

        await Db.SaveChangesAsync();
        return Ok(ToDto(course));
    }

    // 코스 삭제
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var user = await GetCurrentUserAsync();
        if (user is null) return Unauthorized();

        var course = await Db.Courses.FirstOrDefaultAsync(c => c.Id == id);
        if (course is null) return NotFound();
        if (course.UserId != user.Id) return Forbid();

        Db.Courses.Remove(course);
        await Db.SaveChangesAsync();
        return NoContent();
    }

    private LineString ToLineString(List<CoordinateDto> waypoints)
    {
        var coords = waypoints
            .Select(w => new Coordinate(w.Lng, w.Lat))
            .ToArray();
        return GeoFactory.CreateLineString(coords);
    }

    private static List<CoordinateDto> ToWaypoints(LineString? line) =>
        line?.Coordinates.Select(c => new CoordinateDto(c.Y, c.X)).ToList() ?? [];

    private static CourseResponseDto ToDto(Course c) =>
        new(c.Id, c.UserId, c.User.Name, c.Name, c.Description,
            c.IsPublic, c.DistanceMeters, ToWaypoints(c.Path), c.CreatedAt);
}

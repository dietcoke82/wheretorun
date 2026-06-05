using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhereToRun.Api.Data;
using WhereToRun.Api.DTOs;
using WhereToRun.Api.Models;

namespace WhereToRun.Api.Controllers;

[Authorize]
public class UsersController(AppDbContext db) : ApiControllerBase(db)
{
    // 로그인 후 처음 호출 — DB에 유저 없으면 생성, 있으면 업데이트
    [HttpPost("me")]
    public async Task<ActionResult<UserResponseDto>> Upsert([FromBody] UserUpsertDto dto)
    {
        var cognitoId = GetCognitoId();
        if (cognitoId is null) return Unauthorized();

        var user = await GetCurrentUserAsync();
        if (user is null)
        {
            user = new User
            {
                Id = Guid.NewGuid(),
                CognitoId = cognitoId,
                Email = dto.Email,
                Name = dto.Name
            };
            Db.Users.Add(user);
        }
        else
        {
            user.Name = dto.Name;
        }

        await Db.SaveChangesAsync();
        return Ok(ToDto(user));
    }

    // 내 프로필 조회
    [HttpGet("me")]
    public async Task<ActionResult<UserResponseDto>> GetMe()
    {
        var user = await GetCurrentUserAsync();
        if (user is null) return NotFound();
        return Ok(ToDto(user));
    }

    private static UserResponseDto ToDto(User u) =>
        new(u.Id, u.Name, u.Email, u.ProfileImageUrl, u.CreatedAt);
}

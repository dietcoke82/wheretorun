using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WhereToRun.Api.Data;
using WhereToRun.Api.Models;

namespace WhereToRun.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class ApiControllerBase(AppDbContext db) : ControllerBase
{
    protected readonly AppDbContext Db = db;

    // Cognito JWT의 "sub" 클레임 = 유저 고유 ID
    protected string? GetCognitoId() =>
        User.FindFirst("sub")?.Value;

    protected async Task<User?> GetCurrentUserAsync()
    {
        var cognitoId = GetCognitoId();
        if (cognitoId is null) return null;
        return await Db.Users.FirstOrDefaultAsync(u => u.CognitoId == cognitoId);
    }
}

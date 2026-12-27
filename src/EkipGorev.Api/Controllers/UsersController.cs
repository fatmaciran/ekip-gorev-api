using EkipGorev.Api.Contracts;
using EkipGorev.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EkipGorev.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(AppDbContext db) : ControllerBase
{
    /// <summary>Görev atanabilecek kullanıcıları listeler.</summary>
    [HttpGet]
    public async Task<List<UserResponse>> GetAll(CancellationToken ct) =>
        await db.Users
            .OrderBy(u => u.Id)
            .Select(u => new UserResponse(u.Id, u.Name, u.Role))
            .ToListAsync(ct);
}

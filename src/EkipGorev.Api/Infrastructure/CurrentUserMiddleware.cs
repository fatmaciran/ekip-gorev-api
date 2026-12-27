using EkipGorev.Api.Data;
using EkipGorev.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace EkipGorev.Api.Infrastructure;

/// <summary>İsteği yapan kullanıcıyı X-User-Id başlığından bulur; bulamazsa isteği reddeder.</summary>
public class CurrentUserMiddleware(RequestDelegate next)
{
    public const string HeaderName = "X-User-Id";

    public async Task InvokeAsync(HttpContext context, AppDbContext db, CurrentUser currentUser)
    {
        if (!int.TryParse(context.Request.Headers[HeaderName], out var userId))
        {
            throw new DomainException(ErrorKind.Unauthenticated, "user_not_specified",
                $"İsteği yapan kullanıcının Id değeri {HeaderName} başlığında gönderilmelidir.");
        }

        currentUser.User = await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == userId, context.RequestAborted)
            ?? throw new DomainException(ErrorKind.Unauthenticated, "user_not_found",
                $"Id değeri {userId} olan bir kullanıcı yok.");

        await next(context);
    }
}

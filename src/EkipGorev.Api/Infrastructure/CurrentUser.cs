using EkipGorev.Api.Domain;

namespace EkipGorev.Api.Infrastructure;

/// <summary>İsteği yapan kullanıcı. İstek başına bir kez <see cref="CurrentUserMiddleware"/> tarafından doldurulur.</summary>
public class CurrentUser
{
    private User? _user;

    public User User
    {
        get => _user ?? throw new InvalidOperationException("İsteği yapan kullanıcı henüz belirlenmedi.");
        set => _user = value;
    }
}

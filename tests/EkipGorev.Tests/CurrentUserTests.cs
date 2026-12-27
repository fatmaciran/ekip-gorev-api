using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EkipGorev.Api.Infrastructure;

namespace EkipGorev.Tests;

public sealed class CurrentUserTests : IDisposable
{
    private readonly ApiFactory _api = new();

    public void Dispose() => _api.Dispose();

    [Theory]
    [InlineData(null, "user_not_specified")]
    [InlineData("mehmet", "user_not_specified")]
    [InlineData("99", "user_not_found")]
    public async Task Kullanici_belirtilmemisse_veya_bulunamazsa_istek_reddedilir(string? userId, string expectedCode)
    {
        var client = _api.CreateClient();
        if (userId is not null)
        {
            client.DefaultRequestHeaders.Add(CurrentUserMiddleware.HeaderName, userId);
        }

        var response = await client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(expectedCode, error.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Hazir_kullanicilar_ilk_acilista_veritabaninda_bulunur()
    {
        var users = await _api.CreateClientFor(ApiFactory.Mehmet).GetFromJsonAsync<JsonElement>("/api/users");

        var names = users.EnumerateArray().Select(u => u.GetProperty("name").GetString());
        Assert.Equal(["Ayşe", "Mehmet", "Zeynep", "Can"], names);
    }
}

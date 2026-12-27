using EkipGorev.Api.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace EkipGorev.Tests;

/// <summary>API'yi her test sınıfı örneği için ayrı, geçici bir SQLite dosyasıyla ayağa kaldırır.</summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    public const int Ayse = 1;
    public const int Mehmet = 2;
    public const int Zeynep = 3;
    public const int Can = 4;

    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"ekipgorev-test-{Guid.NewGuid():N}.db");

    private string ConnectionString => $"Data Source={_databasePath}";

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseSetting("ConnectionStrings:Default", ConnectionString);

    public HttpClient CreateClientFor(int userId)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Add(CurrentUserMiddleware.HeaderName, userId.ToString());
        return client;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        using (var connection = new SqliteConnection(ConnectionString))
        {
            SqliteConnection.ClearPool(connection);
        }

        File.Delete(_databasePath);
    }
}

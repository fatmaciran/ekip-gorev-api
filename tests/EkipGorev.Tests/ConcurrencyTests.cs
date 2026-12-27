using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using static EkipGorev.Tests.ApiClientExtensions;

namespace EkipGorev.Tests;

/// <summary>Aynı anda gelen isteklerin 3 aktif görev sınırını aşamadığını sınar.</summary>
public sealed class ConcurrencyTests : IDisposable
{
    private readonly ApiFactory _api = new();
    private readonly HttpClient _ayse;
    private readonly HttpClient _mehmet;

    public ConcurrencyTests()
    {
        _ayse = _api.CreateClientFor(ApiFactory.Ayse);
        _mehmet = _api.CreateClientFor(ApiFactory.Mehmet);
    }

    public void Dispose() => _api.Dispose();

    [Fact]
    public async Task Ayni_anda_baslatilan_gorevler_siniri_asamaz()
    {
        var taskIds = new List<int>();
        for (var i = 0; i < 10; i++)
        {
            taskIds.Add(await _ayse.CreateTaskAsync(ApiFactory.Mehmet));
        }

        // Görevlerin yarısını Mehmet, yarısını yöneticisi Ayşe başlatır.
        var responses = await Task.WhenAll(taskIds.Select((id, i) =>
            (i % 2 == 0 ? _mehmet : _ayse).ChangeStatusAsync(id, "InProgress")));

        Assert.Equal(3, responses.Count(r => r.StatusCode == HttpStatusCode.OK));
        Assert.Equal(7, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
        Assert.Equal(3, await CountMehmetsActiveTasksAsync());
    }

    [Fact]
    public async Task Ayni_anda_baslatma_ve_atama_siniri_asamaz()
    {
        await _ayse.CreateActiveTaskAsync(ApiFactory.Mehmet);
        await _ayse.CreateActiveTaskAsync(ApiFactory.Mehmet);
        var waiting = await _ayse.CreateTaskAsync(ApiFactory.Mehmet);
        var cansActiveTask = await _ayse.CreateActiveTaskAsync(ApiFactory.Can);

        await Task.WhenAll(
            _mehmet.ChangeStatusAsync(waiting, "InProgress"),
            _ayse.PutAsJsonAsync($"/api/tasks/{cansActiveTask}", TaskBody(ApiFactory.Mehmet)));

        Assert.Equal(3, await CountMehmetsActiveTasksAsync());
    }

    private async Task<int> CountMehmetsActiveTasksAsync()
    {
        var page = await _ayse.GetFromJsonAsync<JsonElement>(
            $"/api/tasks?assigneeId={ApiFactory.Mehmet}&status=InProgress");
        return page.GetProperty("totalCount").GetInt32();
    }
}

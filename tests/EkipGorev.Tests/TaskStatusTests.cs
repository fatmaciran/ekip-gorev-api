using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using static EkipGorev.Tests.ApiClientExtensions;

namespace EkipGorev.Tests;

/// <summary>İş kurallarının API üzerinden, gerçek veritabanıyla da uygulandığını sınar.</summary>
public sealed class TaskStatusTests : IDisposable
{
    private readonly ApiFactory _api = new();
    private readonly HttpClient _ayse;
    private readonly HttpClient _mehmet;
    private readonly HttpClient _zeynep;

    public TaskStatusTests()
    {
        _ayse = _api.CreateClientFor(ApiFactory.Ayse);
        _mehmet = _api.CreateClientFor(ApiFactory.Mehmet);
        _zeynep = _api.CreateClientFor(ApiFactory.Zeynep);
    }

    public void Dispose() => _api.Dispose();

    [Fact]
    public async Task Durum_gecmisi_kimin_neyi_degistirdigini_gosterir()
    {
        var id = await _zeynep.CreateTaskAsync(ApiFactory.Mehmet);
        await _mehmet.ChangeStatusAsync(id, "InProgress");
        await _ayse.ChangeStatusAsync(id, "Done");

        var history = await _zeynep.GetFromJsonAsync<JsonElement>($"/api/tasks/{id}/status-changes");

        var summary = history.EnumerateArray().Select(c =>
            $"{c.GetProperty("changedByName")}: {c.GetProperty("fromStatus")} > {c.GetProperty("toStatus")}");
        Assert.Equal(["Mehmet: ToDo > InProgress", "Ayşe: InProgress > Done"], summary);
    }

    [Fact]
    public async Task Zeynep_Mehmetin_gorevini_ilerletemez()
    {
        var id = await _zeynep.CreateTaskAsync(ApiFactory.Mehmet);

        var response = await _zeynep.ChangeStatusAsync(id, "InProgress");

        await response.AssertErrorAsync(HttpStatusCode.Forbidden, "status_change_forbidden");
    }

    [Fact]
    public async Task Acik_alt_gorevi_olan_gorev_Done_yapilamaz()
    {
        var id = await _ayse.CreateActiveTaskAsync(ApiFactory.Mehmet);
        var subTaskId = await _mehmet.AddSubTaskAsync(id);

        await (await _mehmet.ChangeStatusAsync(id, "Done")).AssertErrorAsync(HttpStatusCode.Conflict, "open_subtasks");

        await _mehmet.CompleteSubTaskAsync(id, subTaskId);
        Assert.Equal(HttpStatusCode.OK, (await _mehmet.ChangeStatusAsync(id, "Done")).StatusCode);
    }

    [Fact]
    public async Task Aktif_gorev_siniri_baslatarak_da_atayarak_da_asilamaz()
    {
        for (var i = 0; i < 3; i++)
        {
            await _ayse.CreateActiveTaskAsync(ApiFactory.Mehmet);
        }
        var waiting = await _ayse.CreateTaskAsync(ApiFactory.Mehmet);
        var zeynepsActiveTask = await _ayse.CreateActiveTaskAsync(ApiFactory.Zeynep);

        var start = await _mehmet.ChangeStatusAsync(waiting, "InProgress");
        await start.AssertErrorAsync(HttpStatusCode.Conflict, "active_task_limit_reached");

        var reassign = await _ayse.PutAsJsonAsync($"/api/tasks/{zeynepsActiveTask}", TaskBody(ApiFactory.Mehmet));
        await reassign.AssertErrorAsync(HttpStatusCode.Conflict, "active_task_limit_reached");
    }

    [Fact]
    public async Task Siniri_dolu_kullanicinin_aktif_gorevi_guncellenebilir()
    {
        var id = 0;
        for (var i = 0; i < 3; i++)
        {
            id = await _ayse.CreateActiveTaskAsync(ApiFactory.Mehmet);
        }

        var response = await _mehmet.PutAsJsonAsync($"/api/tasks/{id}", TaskBody(ApiFactory.Mehmet, "Yeni başlık"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}

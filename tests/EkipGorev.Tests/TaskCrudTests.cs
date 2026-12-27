using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using static EkipGorev.Tests.ApiClientExtensions;

namespace EkipGorev.Tests;

public sealed class TaskCrudTests : IDisposable
{
    private readonly ApiFactory _api = new();
    private readonly HttpClient _client;

    public TaskCrudTests() => _client = _api.CreateClientFor(ApiFactory.Zeynep);

    public void Dispose() => _api.Dispose();

    [Fact]
    public async Task Yeni_gorev_ToDo_durumunda_baslar()
    {
        var id = await _client.CreateTaskAsync(ApiFactory.Mehmet, "Giriş sayfası");

        var task = await _client.GetFromJsonAsync<JsonElement>($"/api/tasks/{id}");

        Assert.Equal("ToDo", task.GetProperty("status").GetString());
        Assert.Equal("Giriş sayfası", task.GetProperty("title").GetString());
        Assert.Equal("Mehmet", task.GetProperty("assigneeName").GetString());
    }

    [Fact]
    public async Task Gorev_guncellenebilir_ve_silinebilir()
    {
        var id = await _client.CreateTaskAsync(ApiFactory.Mehmet);

        var updated = await _client.PutAsJsonAsync($"/api/tasks/{id}", TaskBody(ApiFactory.Can, "Yeni başlık"));
        var task = await updated.ReadJsonAsync();
        Assert.Equal("Yeni başlık", task.GetProperty("title").GetString());
        Assert.Equal("Can", task.GetProperty("assigneeName").GetString());

        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync($"/api/tasks/{id}")).StatusCode);
        await (await _client.GetAsync($"/api/tasks/{id}")).AssertErrorAsync(HttpStatusCode.NotFound, "task_not_found");
        await (await _client.DeleteAsync($"/api/tasks/{id}")).AssertErrorAsync(HttpStatusCode.NotFound, "task_not_found");
    }

    [Fact]
    public async Task Liste_sayfalanir_ve_atanan_kisi_ile_duruma_gore_filtrelenir()
    {
        for (var i = 0; i < 3; i++)
        {
            await _client.CreateTaskAsync(ApiFactory.Mehmet);
        }
        await _client.CreateTaskAsync(ApiFactory.Can);

        var page = await _client.GetFromJsonAsync<JsonElement>(
            $"/api/tasks?assigneeId={ApiFactory.Mehmet}&status=ToDo&page=2&pageSize=2");
        Assert.Equal(3, page.GetProperty("totalCount").GetInt32());
        Assert.Single(page.GetProperty("items").EnumerateArray());

        var done = await _client.GetFromJsonAsync<JsonElement>("/api/tasks?status=Done");
        Assert.Equal(0, done.GetProperty("totalCount").GetInt32());
    }

    [Theory]
    [InlineData("""{ "title": " ", "assigneeId": 2, "priority": "Low", "dueDate": "2030-01-15" }""")]
    [InlineData("""{ "title": "Eksik alanlar" }""")]
    [InlineData("""{ "title": "Geçersiz öncelik", "assigneeId": 2, "priority": "Acil", "dueDate": "2030-01-15" }""")]
    [InlineData("""{ "title": "Durum", "assigneeId": 2, "priority": "Low", "dueDate": "2030-01-15", "status": "Done" }""")]
    public async Task Gecersiz_gorev_reddedilir(string body)
    {
        var response = await _client.PostAsync("/api/tasks", new StringContent(body, null, "application/json"));

        await response.AssertErrorAsync(HttpStatusCode.BadRequest, "validation_failed");
    }

    [Fact]
    public async Task Olmayan_kullaniciya_gorev_atanamaz()
    {
        var response = await _client.PostAsJsonAsync("/api/tasks", TaskBody(assigneeId: 99));

        await response.AssertErrorAsync(HttpStatusCode.BadRequest, "assignee_not_found");
    }

    [Theory]
    [InlineData("page=0")]
    [InlineData("pageSize=101")]
    [InlineData("status=Bitti")]
    public async Task Gecersiz_liste_parametresi_reddedilir(string query)
    {
        var response = await _client.GetAsync($"/api/tasks?{query}");

        await response.AssertErrorAsync(HttpStatusCode.BadRequest, "validation_failed");
    }
}

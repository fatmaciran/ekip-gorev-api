using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace EkipGorev.Tests;

public sealed class SubTaskTests : IDisposable
{
    private readonly ApiFactory _api = new();
    private readonly HttpClient _client;

    public SubTaskTests() => _client = _api.CreateClientFor(ApiFactory.Mehmet);

    public void Dispose() => _api.Dispose();

    [Fact]
    public async Task Alt_gorev_eklenir_ve_tamamlandi_olarak_isaretlenir()
    {
        var taskId = await _client.CreateTaskAsync(ApiFactory.Mehmet);
        var first = await _client.AddSubTaskAsync(taskId);
        await _client.AddSubTaskAsync(taskId);

        var response = await _client.CompleteSubTaskAsync(taskId, first);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var task = await _client.GetFromJsonAsync<JsonElement>($"/api/tasks/{taskId}");
        var completed = task.GetProperty("subTasks").EnumerateArray().Select(s => s.GetProperty("isCompleted").GetBoolean());
        Assert.Equal([true, false], completed);
    }

    [Fact]
    public async Task Alt_gorev_baska_bir_gorevin_adresinden_tamamlanamaz()
    {
        var taskId = await _client.CreateTaskAsync(ApiFactory.Mehmet);
        var otherTaskId = await _client.CreateTaskAsync(ApiFactory.Mehmet);
        var subTaskId = await _client.AddSubTaskAsync(taskId);

        var response = await _client.CompleteSubTaskAsync(otherTaskId, subTaskId);

        await response.AssertErrorAsync(HttpStatusCode.NotFound, "subtask_not_found");
    }

    [Fact]
    public async Task Olmayan_goreve_alt_gorev_eklenemez()
    {
        var response = await _client.PostAsJsonAsync("/api/tasks/999/subtasks", new { title = "Alt görev" });

        await response.AssertErrorAsync(HttpStatusCode.NotFound, "task_not_found");
    }
}

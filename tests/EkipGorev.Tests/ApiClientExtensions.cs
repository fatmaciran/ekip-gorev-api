using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace EkipGorev.Tests;

/// <summary>Testlerin iş kuralına odaklanabilmesi için sık kullanılan istekler.</summary>
public static class ApiClientExtensions
{
    public static object TaskBody(int assigneeId, string title = "Test görevi") => new
    {
        title,
        assigneeId,
        priority = "Medium",
        dueDate = "2030-01-15"
    };

    public static async Task<int> CreateTaskAsync(this HttpClient client, int assigneeId, string title = "Test görevi")
    {
        var response = await client.PostAsJsonAsync("/api/tasks", TaskBody(assigneeId, title));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("id").GetInt32();
    }

    public static async Task<int> AddSubTaskAsync(this HttpClient client, int taskId, string title = "Alt görev")
    {
        var response = await client.PostAsJsonAsync($"/api/tasks/{taskId}/subtasks", new { title });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("id").GetInt32();
    }

    public static Task<HttpResponseMessage> CompleteSubTaskAsync(this HttpClient client, int taskId, int subTaskId) =>
        client.PostAsync($"/api/tasks/{taskId}/subtasks/{subTaskId}/complete", null);

    public static Task<HttpResponseMessage> ChangeStatusAsync(this HttpClient client, int taskId, string status) =>
        client.PatchAsJsonAsync($"/api/tasks/{taskId}/status", new { status });

    public static async Task<int> CreateActiveTaskAsync(this HttpClient manager, int assigneeId)
    {
        var id = await manager.CreateTaskAsync(assigneeId);
        Assert.Equal(HttpStatusCode.OK, (await manager.ChangeStatusAsync(id, "InProgress")).StatusCode);
        return id;
    }

    public static Task<JsonElement> ReadJsonAsync(this HttpResponseMessage response) =>
        response.Content.ReadFromJsonAsync<JsonElement>();

    public static async Task AssertErrorAsync(this HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        var error = await response.ReadJsonAsync();
        Assert.Equal(code, error.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(error.GetProperty("detail").GetString()));
    }
}

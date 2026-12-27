using EkipGorev.Api.Contracts;
using EkipGorev.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EkipGorev.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController(TaskService tasks) : ControllerBase
{
    /// <summary>Görevleri sayfalı listeler; duruma ve atanan kişiye göre filtrelenebilir.</summary>
    [HttpGet]
    public Task<PagedResponse<TaskResponse>> List([FromQuery] TaskListQuery query, CancellationToken ct) =>
        tasks.ListAsync(query, ct);

    [HttpGet("{id:int}")]
    public Task<TaskResponse> Get(int id, CancellationToken ct) =>
        tasks.GetAsync(id, ct);

    /// <summary>Yeni görev oluşturur. Görev her zaman ToDo durumunda başlar.</summary>
    [HttpPost]
    [ProducesResponseType<TaskResponse>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(SaveTaskRequest request, CancellationToken ct)
    {
        var task = await tasks.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = task.Id }, task);
    }

    /// <summary>Görevin bilgilerini günceller. Durum buradan değiştirilemez.</summary>
    [HttpPut("{id:int}")]
    public Task<TaskResponse> Update(int id, SaveTaskRequest request, CancellationToken ct) =>
        tasks.UpdateAsync(id, request, ct);

    /// <summary>Görevi alt görevleri ve durum geçmişiyle birlikte siler.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await tasks.DeleteAsync(id, ct);
        return NoContent();
    }
}

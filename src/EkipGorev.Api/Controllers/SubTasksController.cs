using EkipGorev.Api.Contracts;
using EkipGorev.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EkipGorev.Api.Controllers;

[ApiController]
[Route("api/tasks/{taskId:int}/subtasks")]
public class SubTasksController(SubTaskService subTasks) : ControllerBase
{
    /// <summary>Göreve alt görev ekler. Tamamlanmış göreve alt görev eklenemez.</summary>
    [HttpPost]
    [ProducesResponseType<SubTaskResponse>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Add(int taskId, AddSubTaskRequest request, CancellationToken ct)
    {
        var subTask = await subTasks.AddAsync(taskId, request.Title, ct);
        return CreatedAtAction(nameof(TasksController.Get), "Tasks", new { id = taskId }, subTask);
    }

    /// <summary>Alt görevi tamamlandı olarak işaretler. Zaten tamamlanmışsa sonuç değişmez.</summary>
    [HttpPost("{subTaskId:int}/complete")]
    public Task<SubTaskResponse> Complete(int taskId, int subTaskId, CancellationToken ct) =>
        subTasks.CompleteAsync(taskId, subTaskId, ct);
}

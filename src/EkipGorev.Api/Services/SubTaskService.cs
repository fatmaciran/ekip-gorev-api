using EkipGorev.Api.Contracts;
using EkipGorev.Api.Data;
using EkipGorev.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace EkipGorev.Api.Services;

public class SubTaskService(AppDbContext db)
{
    public async Task<SubTaskResponse> AddAsync(int taskId, string title, CancellationToken ct)
    {
        var task = await db.Tasks.FindTaskAsync(taskId, ct);

        var subTask = task.AddSubTask(title);
        await db.SaveChangesAsync(ct);

        return ToResponse(subTask);
    }

    public async Task<SubTaskResponse> CompleteAsync(int taskId, int subTaskId, CancellationToken ct)
    {
        var task = await db.Tasks.Include(t => t.SubTasks).FindTaskAsync(taskId, ct);

        var subTask = task.CompleteSubTask(subTaskId);
        await db.SaveChangesAsync(ct);

        return ToResponse(subTask);
    }

    private static SubTaskResponse ToResponse(SubTask subTask) =>
        new(subTask.Id, subTask.Title, subTask.IsCompleted);
}

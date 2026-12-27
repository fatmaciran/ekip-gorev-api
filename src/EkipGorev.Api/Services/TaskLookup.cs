using EkipGorev.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace EkipGorev.Api.Services;

public static class TaskLookup
{
    public static async Task<TaskItem> FindTaskAsync(this IQueryable<TaskItem> tasks, int id, CancellationToken ct) =>
        await tasks.SingleOrDefaultAsync(t => t.Id == id, ct) ?? throw NotFound(id);

    public static Task<int> CountOtherActiveTasksAsync(
        this IQueryable<TaskItem> tasks, int assigneeId, int exceptTaskId, CancellationToken ct) =>
        tasks.CountAsync(
            t => t.AssigneeId == assigneeId && t.Status == TaskItemStatus.InProgress && t.Id != exceptTaskId, ct);

    public static DomainException NotFound(int id) =>
        new(ErrorKind.NotFound, "task_not_found", $"Id değeri {id} olan bir görev yok.");
}

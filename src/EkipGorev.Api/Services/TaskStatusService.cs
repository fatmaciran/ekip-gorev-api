using EkipGorev.Api.Contracts;
using EkipGorev.Api.Data;
using EkipGorev.Api.Domain;
using EkipGorev.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace EkipGorev.Api.Services;

public class TaskStatusService(AppDbContext db, CurrentUser currentUser, TimeProvider clock)
{
    public async Task ChangeAsync(int taskId, TaskItemStatus newStatus, CancellationToken ct)
    {
        await using var transaction = await db.BeginWriteTransactionAsync(ct);
        var task = await db.Tasks.Include(t => t.SubTasks).FindTaskAsync(taskId, ct);
        var otherActiveTasks = await db.Tasks.CountOtherActiveTasksAsync(task.AssigneeId, taskId, ct);

        task.ChangeStatus(newStatus, currentUser.User, otherActiveTasks, clock.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }

    public async Task<List<StatusChangeResponse>> GetHistoryAsync(int taskId, CancellationToken ct)
    {
        if (!await db.Tasks.AnyAsync(t => t.Id == taskId, ct))
        {
            throw TaskLookup.NotFound(taskId);
        }

        return await db.StatusChanges
            .Where(c => c.TaskItemId == taskId)
            .OrderBy(c => c.Id)
            .Select(c => new StatusChangeResponse(
                c.ChangedByUserId, c.ChangedByUser!.Name, c.FromStatus, c.ToStatus, c.ChangedAt))
            .ToListAsync(ct);
    }
}

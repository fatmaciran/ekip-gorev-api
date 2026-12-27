using EkipGorev.Api.Contracts;
using EkipGorev.Api.Data;
using EkipGorev.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace EkipGorev.Api.Services;

public class TaskService(AppDbContext db, TimeProvider clock)
{
    public async Task<PagedResponse<TaskResponse>> ListAsync(TaskListQuery query, CancellationToken ct)
    {
        var tasks = db.Tasks.AsQueryable();

        if (query.Status is { } status)
        {
            tasks = tasks.Where(t => t.Status == status);
        }

        if (query.AssigneeId is { } assigneeId)
        {
            tasks = tasks.Where(t => t.AssigneeId == assigneeId);
        }

        var totalCount = await tasks.CountAsync(ct);
        var items = await tasks
            .OrderBy(t => t.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(TaskResponse.FromTask)
            .ToListAsync(ct);

        return new PagedResponse<TaskResponse>(items, query.Page, query.PageSize, totalCount);
    }

    public async Task<TaskResponse> GetAsync(int id, CancellationToken ct) =>
        await db.Tasks.Where(t => t.Id == id).Select(TaskResponse.FromTask).SingleOrDefaultAsync(ct)
        ?? throw TaskNotFound(id);

    public async Task<TaskResponse> CreateAsync(SaveTaskRequest request, CancellationToken ct)
    {
        await EnsureAssigneeExistsAsync(request.AssigneeId!.Value, ct);

        var task = new TaskItem(
            request.Title,
            request.Description,
            request.AssigneeId.Value,
            request.Priority!.Value,
            request.DueDate!.Value,
            clock.GetUtcNow().UtcDateTime);

        db.Tasks.Add(task);
        await db.SaveChangesAsync(ct);

        return await GetAsync(task.Id, ct);
    }

    public async Task<TaskResponse> UpdateAsync(int id, SaveTaskRequest request, CancellationToken ct)
    {
        var task = await FindAsync(id, ct);
        await EnsureAssigneeExistsAsync(request.AssigneeId!.Value, ct);

        task.UpdateDetails(request.Title, request.Description, request.Priority!.Value, request.DueDate!.Value);
        task.AssignTo(request.AssigneeId.Value);
        await db.SaveChangesAsync(ct);

        return await GetAsync(id, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        // Alt görevler ve durum geçmişi veritabanındaki "cascade" kuralıyla birlikte silinir.
        var deletedCount = await db.Tasks.Where(t => t.Id == id).ExecuteDeleteAsync(ct);
        if (deletedCount == 0)
        {
            throw TaskNotFound(id);
        }
    }

    private async Task<TaskItem> FindAsync(int id, CancellationToken ct) =>
        await db.Tasks.SingleOrDefaultAsync(t => t.Id == id, ct) ?? throw TaskNotFound(id);

    private async Task EnsureAssigneeExistsAsync(int assigneeId, CancellationToken ct)
    {
        if (!await db.Users.AnyAsync(u => u.Id == assigneeId, ct))
        {
            throw new DomainException(ErrorKind.Invalid, "assignee_not_found",
                $"Görev atanamadı: Id değeri {assigneeId} olan bir kullanıcı yok.");
        }
    }

    private static DomainException TaskNotFound(int id) =>
        new(ErrorKind.NotFound, "task_not_found", $"Id değeri {id} olan bir görev yok.");
}

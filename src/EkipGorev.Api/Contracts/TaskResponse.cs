using System.Linq.Expressions;
using EkipGorev.Api.Domain;

namespace EkipGorev.Api.Contracts;

public record TaskResponse(
    int Id,
    string Title,
    string? Description,
    int AssigneeId,
    string AssigneeName,
    TaskPriority Priority,
    DateOnly DueDate,
    TaskItemStatus Status,
    DateTime CreatedAt,
    DateTime? StartedAt,
    DateTime? CompletedAt,
    IReadOnlyList<SubTaskResponse> SubTasks)
{
    /// <summary>EF Core bu ifadeyi SQL'e çevirir; yalnızca gereken sütunlar okunur.</summary>
    public static readonly Expression<Func<TaskItem, TaskResponse>> FromTask = task => new TaskResponse(
        task.Id,
        task.Title,
        task.Description,
        task.AssigneeId,
        task.Assignee!.Name,
        task.Priority,
        task.DueDate,
        task.Status,
        task.CreatedAt,
        task.StartedAt,
        task.CompletedAt,
        task.SubTasks
            .OrderBy(s => s.Id)
            .Select(s => new SubTaskResponse(s.Id, s.Title, s.IsCompleted))
            .ToList());
}

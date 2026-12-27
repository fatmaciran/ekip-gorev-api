namespace EkipGorev.Api.Domain;

public class TaskItem
{
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 2000;

    private readonly List<SubTask> _subTasks = [];
    private readonly List<StatusChange> _statusChanges = [];

    public int Id { get; private set; }
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public int AssigneeId { get; private set; }
    public User? Assignee { get; private set; }
    public TaskPriority Priority { get; private set; }
    public DateOnly DueDate { get; private set; }
    public TaskItemStatus Status { get; private set; } = TaskItemStatus.ToDo;
    public DateTime CreatedAt { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    public IReadOnlyCollection<SubTask> SubTasks => _subTasks;
    public IReadOnlyCollection<StatusChange> StatusChanges => _statusChanges;

    public TaskItem(
        string title,
        string? description,
        int assigneeId,
        TaskPriority priority,
        DateOnly dueDate,
        DateTime createdAt)
    {
        Title = title;
        Description = description;
        AssigneeId = assigneeId;
        Priority = priority;
        DueDate = dueDate;
        CreatedAt = createdAt;
    }

    public void UpdateDetails(string title, string? description, TaskPriority priority, DateOnly dueDate)
    {
        Title = title;
        Description = description;
        Priority = priority;
        DueDate = dueDate;
    }

    public void AssignTo(int assigneeId)
    {
        AssigneeId = assigneeId;
    }

    public SubTask AddSubTask(string title)
    {
        // Aksi halde Done durumundaki bir görevin tamamlanmamış alt görevi olabilirdi.
        if (Status == TaskItemStatus.Done)
        {
            throw new DomainException(ErrorKind.Conflict, "task_already_done",
                "Tamamlanmış bir göreve alt görev eklenemez.");
        }

        var subTask = new SubTask(title);
        _subTasks.Add(subTask);
        return subTask;
    }

    public SubTask CompleteSubTask(int subTaskId)
    {
        var subTask = _subTasks.SingleOrDefault(s => s.Id == subTaskId)
            ?? throw new DomainException(ErrorKind.NotFound, "subtask_not_found",
                $"Bu görevin Id değeri {subTaskId} olan bir alt görevi yok.");

        subTask.Complete();
        return subTask;
    }
}

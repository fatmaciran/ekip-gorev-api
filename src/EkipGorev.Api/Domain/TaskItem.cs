namespace EkipGorev.Api.Domain;

public class TaskItem
{
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 2000;
    public const int MaxActiveTasksPerUser = 3;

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

    /// <param name="assigneeId">Görevin yeni sahibi.</param>
    /// <param name="otherActiveTasks">Yeni sahibinin, bu görev dışında In Progress durumundaki görev sayısı.</param>
    public void AssignTo(int assigneeId, int otherActiveTasks)
    {
        if (assigneeId == AssigneeId)
        {
            return;
        }

        if (Status == TaskItemStatus.InProgress)
        {
            EnsureActiveTaskLimit(otherActiveTasks);
        }

        AssigneeId = assigneeId;
    }

    /// <param name="newStatus">Geçilmek istenen durum.</param>
    /// <param name="actor">Değişikliği yapan kullanıcı.</param>
    /// <param name="otherActiveTasks">Atanan kişinin, bu görev dışında In Progress durumundaki görev sayısı.</param>
    /// <param name="now">Değişikliğin zamanı (UTC).</param>
    public void ChangeStatus(TaskItemStatus newStatus, User actor, int otherActiveTasks, DateTime now)
    {
        if (actor.Id != AssigneeId && !actor.IsManager)
        {
            throw new DomainException(ErrorKind.Forbidden, "status_change_forbidden",
                "Görevin durumunu yalnızca atandığı kişi veya bir yönetici değiştirebilir.");
        }

        switch (Status, newStatus)
        {
            case (TaskItemStatus.ToDo, TaskItemStatus.InProgress):
                EnsureActiveTaskLimit(otherActiveTasks);
                StartedAt = now;
                break;

            case (TaskItemStatus.InProgress, TaskItemStatus.Done):
                EnsureSubTasksCompleted();
                CompletedAt = now;
                break;

            default:
                throw new DomainException(ErrorKind.Conflict, "invalid_status_transition",
                    $"Görev {Status} durumundan {newStatus} durumuna geçirilemez. " +
                    "Durum yalnızca ToDo, InProgress, Done sırasıyla ve birer adım ilerler.");
        }

        _statusChanges.Add(new StatusChange(actor.Id, Status, newStatus, now));
        Status = newStatus;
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

    private static void EnsureActiveTaskLimit(int otherActiveTasks)
    {
        if (otherActiveTasks >= MaxActiveTasksPerUser)
        {
            throw new DomainException(ErrorKind.Conflict, "active_task_limit_reached",
                $"Atanan kişinin zaten {otherActiveTasks} aktif görevi var. " +
                $"Bir kullanıcının aynı anda en fazla {MaxActiveTasksPerUser} görevi InProgress olabilir.");
        }
    }

    private void EnsureSubTasksCompleted()
    {
        var openCount = _subTasks.Count(s => !s.IsCompleted);
        if (openCount > 0)
        {
            throw new DomainException(ErrorKind.Conflict, "open_subtasks",
                $"Görev tamamlanamaz: {_subTasks.Count} alt görevden {openCount} tanesi henüz tamamlanmadı.");
        }
    }
}

using EkipGorev.Api.Domain;

namespace EkipGorev.Tests;

/// <summary>İş kurallarını veritabanı ve HTTP olmadan, doğrudan görev nesnesi üzerinde sınar.</summary>
public class TaskItemRuleTests
{
    private static readonly DateTime Now = new(2026, 1, 15, 9, 0, 0, DateTimeKind.Utc);

    private static readonly User Manager = new() { Id = 1, Name = "Ayşe", Role = UserRole.Manager };
    private static readonly User Assignee = new() { Id = 2, Name = "Mehmet", Role = UserRole.Member };
    private static readonly User OtherMember = new() { Id = 3, Name = "Zeynep", Role = UserRole.Member };

    [Fact]
    public void Durum_sirayla_ilerler_ve_her_adim_gecmise_yazilir()
    {
        var task = CreateTask();

        task.ChangeStatus(TaskItemStatus.InProgress, Assignee, otherActiveTasks: 0, Now);
        task.ChangeStatus(TaskItemStatus.Done, Manager, otherActiveTasks: 0, Now.AddHours(5));

        Assert.Equal(TaskItemStatus.Done, task.Status);
        Assert.Equal(Now, task.StartedAt);
        Assert.Equal(Now.AddHours(5), task.CompletedAt);
        Assert.Collection(task.StatusChanges,
            first => Assert.Equal(
                (Assignee.Id, TaskItemStatus.ToDo, TaskItemStatus.InProgress, Now),
                (first.ChangedByUserId, first.FromStatus, first.ToStatus, first.ChangedAt)),
            second => Assert.Equal(
                (Manager.Id, TaskItemStatus.InProgress, TaskItemStatus.Done, Now.AddHours(5)),
                (second.ChangedByUserId, second.FromStatus, second.ToStatus, second.ChangedAt)));
    }

    [Theory]
    [InlineData(TaskItemStatus.ToDo, TaskItemStatus.ToDo)]
    [InlineData(TaskItemStatus.ToDo, TaskItemStatus.Done)]
    [InlineData(TaskItemStatus.InProgress, TaskItemStatus.ToDo)]
    [InlineData(TaskItemStatus.InProgress, TaskItemStatus.InProgress)]
    [InlineData(TaskItemStatus.Done, TaskItemStatus.ToDo)]
    [InlineData(TaskItemStatus.Done, TaskItemStatus.InProgress)]
    [InlineData(TaskItemStatus.Done, TaskItemStatus.Done)]
    public void Adim_atlanamaz_ve_geri_donulemez(TaskItemStatus from, TaskItemStatus to)
    {
        var task = CreateTask(from);
        var recordedChanges = task.StatusChanges.Count;

        var error = Assert.Throws<DomainException>(() => task.ChangeStatus(to, Manager, otherActiveTasks: 0, Now));

        Assert.Equal("invalid_status_transition", error.Code);
        Assert.Equal(from, task.Status);
        Assert.Equal(recordedChanges, task.StatusChanges.Count);
    }

    [Fact]
    public void Baska_bir_uye_durumu_degistiremez()
    {
        var error = Assert.Throws<DomainException>(() =>
            CreateTask().ChangeStatus(TaskItemStatus.InProgress, OtherMember, otherActiveTasks: 0, Now));

        Assert.Equal(ErrorKind.Forbidden, error.Kind);
    }

    [Fact]
    public void Dorduncu_gorev_yonetici_tarafindan_bile_baslatilamaz()
    {
        var task = CreateTask();

        var error = Assert.Throws<DomainException>(() =>
            task.ChangeStatus(TaskItemStatus.InProgress, Manager, otherActiveTasks: 3, Now));

        Assert.Equal("active_task_limit_reached", error.Code);
        Assert.Equal(TaskItemStatus.ToDo, task.Status);
    }

    [Fact]
    public void Ucuncu_gorev_baslatilabilir()
    {
        var task = CreateTask();

        task.ChangeStatus(TaskItemStatus.InProgress, Assignee, otherActiveTasks: 2, Now);

        Assert.Equal(TaskItemStatus.InProgress, task.Status);
    }

    [Fact]
    public void Aktif_gorev_siniri_dolu_kullaniciya_atanamaz()
    {
        var task = CreateTask(TaskItemStatus.InProgress);

        var error = Assert.Throws<DomainException>(() => task.AssignTo(OtherMember.Id, otherActiveTasks: 3));

        Assert.Equal("active_task_limit_reached", error.Code);
        Assert.Equal(Assignee.Id, task.AssigneeId);
    }

    [Theory]
    [InlineData(TaskItemStatus.ToDo)]
    [InlineData(TaskItemStatus.Done)]
    public void Aktif_olmayan_gorev_siniri_dolu_kullaniciya_atanabilir(TaskItemStatus status)
    {
        var task = CreateTask(status);

        task.AssignTo(OtherMember.Id, otherActiveTasks: 3);

        Assert.Equal(OtherMember.Id, task.AssigneeId);
    }

    [Fact]
    public void Tamamlanmamis_alt_gorevi_olan_gorev_Done_yapilamaz()
    {
        var task = CreateTask(TaskItemStatus.InProgress);
        task.AddSubTask("Biten").Complete();
        task.AddSubTask("Biten").Complete();
        var open = task.AddSubTask("Açık");

        var error = Assert.Throws<DomainException>(() =>
            task.ChangeStatus(TaskItemStatus.Done, Assignee, otherActiveTasks: 0, Now));
        Assert.Equal("open_subtasks", error.Code);

        open.Complete();
        task.ChangeStatus(TaskItemStatus.Done, Assignee, otherActiveTasks: 0, Now);
        Assert.Equal(TaskItemStatus.Done, task.Status);
    }

    [Fact]
    public void Tamamlanmis_goreve_alt_gorev_eklenemez()
    {
        var error = Assert.Throws<DomainException>(() => CreateTask(TaskItemStatus.Done).AddSubTask("Geç kalan"));

        Assert.Equal("task_already_done", error.Code);
    }

    private static TaskItem CreateTask(TaskItemStatus status = TaskItemStatus.ToDo)
    {
        var task = new TaskItem("Görev", null, Assignee.Id, TaskPriority.Medium, new DateOnly(2026, 2, 1), Now);

        if (status >= TaskItemStatus.InProgress)
        {
            task.ChangeStatus(TaskItemStatus.InProgress, Assignee, otherActiveTasks: 0, Now);
        }

        if (status == TaskItemStatus.Done)
        {
            task.ChangeStatus(TaskItemStatus.Done, Assignee, otherActiveTasks: 0, Now);
        }

        return task;
    }
}

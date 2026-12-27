using EkipGorev.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace EkipGorev.Api.Data;

/// <summary>
/// Raporu gerçekçi hacimde denemek için rastgele görevler ekler: yaklaşık %70 Done, %5 InProgress, %25 ToDo.
/// Var olan verileri silmez ve 3 aktif görev sınırını bilerek uygulamaz.
/// </summary>
public class SampleDataSeeder(AppDbContext db, TimeProvider clock)
{
    public const int DefaultTaskCount = 10_000;

    // Sabit başlangıç değeri: her çalıştırma aynı dağılımı üretir, ölçümler karşılaştırılabilir kalır.
    private readonly Random _random = new(2026);

    public async Task SeedAsync(int taskCount)
    {
        var users = await db.Users.AsNoTracking().ToListAsync();
        var now = clock.GetUtcNow().UtcDateTime;

        db.Tasks.AddRange(Enumerable.Range(1, taskCount).Select(number => CreateTask(number, users, now)));
        await db.SaveChangesAsync();
    }

    private TaskItem CreateTask(int number, List<User> users, DateTime now)
    {
        var assignee = users[_random.Next(users.Count)];
        var createdAt = now.AddDays(-20 - _random.NextDouble() * 160);
        var dueDate = DateOnly.FromDateTime(createdAt).AddDays(_random.Next(5, 200));
        var priority = (TaskPriority)_random.Next(3);
        var task = new TaskItem($"Örnek görev {number}", null, assignee.Id, priority, dueDate, createdAt);

        var share = _random.NextDouble();
        if (share < 0.75)
        {
            var startedAt = createdAt.AddDays(_random.NextDouble() * 10);
            task.ChangeStatus(TaskItemStatus.InProgress, assignee, otherActiveTasks: 0, startedAt);

            if (share < 0.70)
            {
                task.ChangeStatus(TaskItemStatus.Done, assignee, otherActiveTasks: 0,
                    startedAt.AddHours(1 + _random.NextDouble() * 200));
            }
        }

        return task;
    }
}

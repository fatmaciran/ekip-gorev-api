using System.Net.Http.Json;
using EkipGorev.Api.Contracts;
using EkipGorev.Api.Data;
using EkipGorev.Api.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace EkipGorev.Tests;

public sealed class WorkloadReportTests : IDisposable
{
    private static readonly DateTime Now = DateTime.UtcNow;
    private static readonly DateOnly Today = DateOnly.FromDateTime(Now);
    private static readonly User Manager = new() { Id = ApiFactory.Ayse, Name = "Ayşe", Role = UserRole.Manager };

    private readonly ApiFactory _api = new();

    public void Dispose() => _api.Dispose();

    [Fact]
    public async Task Rapor_acik_geciken_ve_ortalama_sureyi_hesaplar()
    {
        await SaveAsync(
            OpenTask(dueDate: Today.AddDays(-1)),
            OpenTask(dueDate: Today),
            Started(OpenTask(dueDate: Today.AddDays(-5)), startedAt: Now.AddDays(-6)),
            CompletedTask(completedAt: Now.AddDays(-1), hours: 10),
            CompletedTask(completedAt: Now.AddDays(-29), hours: 20),
            CompletedTask(completedAt: Now.AddDays(-31), hours: 500));

        var mehmet = (await GetReportAsync()).Single(r => r.UserId == ApiFactory.Mehmet);

        Assert.Equal(3, mehmet.OpenTaskCount);
        Assert.Equal(2, mehmet.OverdueTaskCount);
        Assert.Equal(15, mehmet.AverageCompletionHours!.Value, precision: 2);
    }

    [Fact]
    public async Task Hic_gorevi_olmayan_kullanicilar_da_raporda_yer_alir()
    {
        var report = await GetReportAsync();

        Assert.Equal(["Ayşe", "Mehmet", "Zeynep", "Can"], report.Select(r => r.UserName));
        Assert.All(report, r => Assert.Equal((0, 0, null), (r.OpenTaskCount, r.OverdueTaskCount, r.AverageCompletionHours)));
    }

    private static TaskItem OpenTask(DateOnly dueDate) =>
        new("Görev", null, ApiFactory.Mehmet, TaskPriority.Medium, dueDate, Now.AddDays(-60));

    private static TaskItem Started(TaskItem task, DateTime startedAt)
    {
        task.ChangeStatus(TaskItemStatus.InProgress, Manager, otherActiveTasks: 0, startedAt);
        return task;
    }

    private static TaskItem CompletedTask(DateTime completedAt, double hours)
    {
        // Son tarihi geçmiş olsa da Done durumundaki görev gecikmiş sayılmaz.
        var task = Started(OpenTask(dueDate: Today.AddDays(-40)), completedAt.AddHours(-hours));
        task.ChangeStatus(TaskItemStatus.Done, Manager, otherActiveTasks: 0, completedAt);
        return task;
    }

    private async Task SaveAsync(params TaskItem[] tasks)
    {
        using var scope = _api.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Tasks.AddRange(tasks);
        await db.SaveChangesAsync();
    }

    private async Task<List<WorkloadResponse>> GetReportAsync() =>
        (await _api.CreateClientFor(ApiFactory.Zeynep).GetFromJsonAsync<List<WorkloadResponse>>("/api/reports/workload"))!;
}

using EkipGorev.Api.Contracts;
using EkipGorev.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace EkipGorev.Api.Services;

public class WorkloadReportService(AppDbContext db, TimeProvider clock)
{
    private const int CompletionWindowDays = 30;

    public Task<List<WorkloadResponse>> GetAsync(CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(now);
        var completedSince = now.AddDays(-CompletionWindowDays);

        // Ham SQL: EF Core, SQLite'ta iki tarih arasındaki farkın ortalamasını SQL'e çeviremiyor.
        // LEFT JOIN sayesinde hiç görevi olmayan kullanıcılar da raporda kalır.
        // Süslü parantez içindeki değerler sorguya metin olarak değil, parametre olarak eklenir.
        return db.Database.SqlQuery<WorkloadResponse>($"""
            SELECT
                u.Id   AS UserId,
                u.Name AS UserName,
                COUNT(CASE WHEN t.Status <> 'Done' THEN 1 END) AS OpenTaskCount,
                COUNT(CASE WHEN t.Status <> 'Done' AND t.DueDate < {today} THEN 1 END) AS OverdueTaskCount,
                AVG(CASE WHEN t.CompletedAt >= {completedSince}
                         THEN (julianday(t.CompletedAt) - julianday(t.StartedAt)) * 24 END) AS AverageCompletionHours
            FROM Users u
            LEFT JOIN Tasks t ON t.AssigneeId = u.Id
            GROUP BY u.Id, u.Name
            ORDER BY u.Id
            """).ToListAsync(ct);
    }
}

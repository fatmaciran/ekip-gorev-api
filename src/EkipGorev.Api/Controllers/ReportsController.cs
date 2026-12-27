using EkipGorev.Api.Contracts;
using EkipGorev.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EkipGorev.Api.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController(WorkloadReportService workload) : ControllerBase
{
    /// <summary>Her kullanıcının açık ve geciken görev sayısı ile ortalama tamamlama süresi.</summary>
    [HttpGet("workload")]
    public Task<List<WorkloadResponse>> GetWorkload(CancellationToken ct) => workload.GetAsync(ct);
}

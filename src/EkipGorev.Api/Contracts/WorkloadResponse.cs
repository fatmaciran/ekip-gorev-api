namespace EkipGorev.Api.Contracts;

/// <param name="UserId">Kullanıcının Id değeri.</param>
/// <param name="UserName">Kullanıcı adı.</param>
/// <param name="OpenTaskCount">ToDo ve InProgress durumundaki görev sayısı.</param>
/// <param name="OverdueTaskCount">Son tarihi geçmiş ve Done olmayan görev sayısı.</param>
/// <param name="AverageCompletionHours">
/// Son 30 günde tamamlanan görevlerin InProgress'ten Done'a geçme süresinin saat olarak ortalaması.
/// Bu sürede tamamlanan görev yoksa null.
/// </param>
public record WorkloadResponse(
    int UserId,
    string UserName,
    int OpenTaskCount,
    int OverdueTaskCount,
    double? AverageCompletionHours);

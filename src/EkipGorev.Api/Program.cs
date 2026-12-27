using System.Text.Json.Serialization;
using EkipGorev.Api.Data;
using EkipGorev.Api.Infrastructure;
using EkipGorev.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>((services, options) =>
    options.UseSqlite(services.GetRequiredService<IConfiguration>().GetConnectionString("Default")));

builder.Services.AddScoped<CurrentUser>();
builder.Services.AddScoped<TaskService>();
builder.Services.AddScoped<TaskStatusService>();
builder.Services.AddScoped<SubTaskService>();
builder.Services.AddScoped<WorkloadReportService>();
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));

    // Tanınmayan alanlar sessizce yok sayılmaz; örneğin görev güncellerken gönderilen "status" reddedilir.
    options.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
});

builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
{
    if (context.ProblemDetails is HttpValidationProblemDetails or ValidationProblemDetails)
    {
        context.ProblemDetails.Detail = "İstekteki bazı alanlar geçersiz.";
        context.ProblemDetails.Extensions["code"] = "validation_failed";
    }
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerWithUserHeader();

var app = builder.Build();

// Veritabanı ve hazır kullanıcılar ilk açılışta oluşur; ayrıca bir kurulum komutu gerekmez.
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseSwagger();
app.UseSwaggerUI(options => options.EnablePersistAuthorization());

app.UseWhen(
    context => context.Request.Path.StartsWithSegments("/api"),
    api => api.UseMiddleware<CurrentUserMiddleware>());

app.MapControllers();

app.Run();

// Entegrasyon testlerindeki WebApplicationFactory'nin erişebilmesi için.
public partial class Program;

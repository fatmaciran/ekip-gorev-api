using Microsoft.OpenApi.Models;

namespace EkipGorev.Api.Infrastructure;

public static class SwaggerSetup
{
    /// <summary>Swagger'daki "Authorize" düğmesiyle X-User-Id başlığının bütün isteklere eklenmesini sağlar.</summary>
    public static IServiceCollection AddSwaggerWithUserHeader(this IServiceCollection services) =>
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "Ekip Görev API'si", Version = "v1" });

            var userHeader = new OpenApiSecurityScheme
            {
                Name = CurrentUserMiddleware.HeaderName,
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Description = "İsteği yapan kullanıcının Id değeri: 1 Ayşe (yönetici), 2 Mehmet, 3 Zeynep, 4 Can",
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "UserId" }
            };
            options.AddSecurityDefinition("UserId", userHeader);
            options.AddSecurityRequirement(new OpenApiSecurityRequirement { [userHeader] = [] });
        });
}

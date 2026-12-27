using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace EkipGorev.Api.Data;

/// <summary>SQLite saat dilimi bilgisini saklamaz; okunan değerlerin UTC olduğunu burada belirtiriz.</summary>
public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value,
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

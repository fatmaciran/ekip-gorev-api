using System.ComponentModel.DataAnnotations;
using EkipGorev.Api.Domain;

namespace EkipGorev.Api.Contracts;

/// <summary>
/// Görev oluşturma ve güncelleme isteği. Durum burada yer almaz; yalnızca kendi adresinden değiştirilebilir.
/// </summary>
public record SaveTaskRequest(
    [Required(ErrorMessage = "Başlık zorunludur.")]
    [MaxLength(TaskItem.TitleMaxLength, ErrorMessage = "Başlık en fazla {1} karakter olabilir.")]
    string Title,

    [MaxLength(TaskItem.DescriptionMaxLength, ErrorMessage = "Açıklama en fazla {1} karakter olabilir.")]
    string? Description,

    [Required(ErrorMessage = "Atanan kişi zorunludur.")]
    int? AssigneeId,

    [Required(ErrorMessage = "Öncelik zorunludur.")]
    TaskPriority? Priority,

    [Required(ErrorMessage = "Son tarih zorunludur.")]
    DateOnly? DueDate);

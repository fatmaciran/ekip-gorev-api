using System.ComponentModel.DataAnnotations;
using EkipGorev.Api.Domain;

namespace EkipGorev.Api.Contracts;

public record AddSubTaskRequest(
    [Required(ErrorMessage = "Başlık zorunludur.")]
    [MaxLength(SubTask.TitleMaxLength, ErrorMessage = "Başlık en fazla {1} karakter olabilir.")]
    string Title);

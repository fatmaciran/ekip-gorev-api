using System.ComponentModel.DataAnnotations;
using EkipGorev.Api.Domain;

namespace EkipGorev.Api.Contracts;

public record ChangeStatusRequest([Required(ErrorMessage = "Yeni durum zorunludur.")] TaskItemStatus? Status);

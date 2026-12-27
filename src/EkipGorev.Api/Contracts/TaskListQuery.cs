using System.ComponentModel.DataAnnotations;
using EkipGorev.Api.Domain;

namespace EkipGorev.Api.Contracts;

public record TaskListQuery
{
    public TaskItemStatus? Status { get; init; }

    public int? AssigneeId { get; init; }

    [Range(1, 1_000_000, ErrorMessage = "Sayfa numarası {1} ile {2} arasında olmalıdır.")]
    public int Page { get; init; } = 1;

    [Range(1, 100, ErrorMessage = "Sayfa boyutu {1} ile {2} arasında olmalıdır.")]
    public int PageSize { get; init; } = 20;
}

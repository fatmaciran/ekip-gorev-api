using EkipGorev.Api.Domain;

namespace EkipGorev.Api.Contracts;

public record StatusChangeResponse(
    int ChangedByUserId,
    string ChangedByName,
    TaskItemStatus FromStatus,
    TaskItemStatus ToStatus,
    DateTime ChangedAt);

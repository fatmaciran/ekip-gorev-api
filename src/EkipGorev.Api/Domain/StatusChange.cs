namespace EkipGorev.Api.Domain;

/// <summary>Bir görevin durum geçmişindeki tek kayıt: kim, ne zaman, hangi durumdan hangi duruma.</summary>
public class StatusChange
{
    public int Id { get; private set; }
    public int TaskItemId { get; private set; }
    public int ChangedByUserId { get; private set; }
    public User? ChangedByUser { get; private set; }
    public TaskItemStatus FromStatus { get; private set; }
    public TaskItemStatus ToStatus { get; private set; }
    public DateTime ChangedAt { get; private set; }

    public StatusChange(int changedByUserId, TaskItemStatus fromStatus, TaskItemStatus toStatus, DateTime changedAt)
    {
        ChangedByUserId = changedByUserId;
        FromStatus = fromStatus;
        ToStatus = toStatus;
        ChangedAt = changedAt;
    }
}

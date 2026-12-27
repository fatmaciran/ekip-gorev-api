namespace EkipGorev.Api.Domain;

public class SubTask
{
    public const int TitleMaxLength = 200;

    public int Id { get; private set; }
    public int TaskItemId { get; private set; }
    public string Title { get; private set; }
    public bool IsCompleted { get; private set; }

    public SubTask(string title)
    {
        Title = title;
    }

    public void Complete() => IsCompleted = true;
}

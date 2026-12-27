namespace EkipGorev.Api.Domain;

public class User
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public UserRole Role { get; init; }

    public bool IsManager => Role == UserRole.Manager;
}

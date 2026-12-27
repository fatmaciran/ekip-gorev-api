namespace EkipGorev.Api.Domain;

public enum ErrorKind
{
    Invalid,
    Unauthenticated,
    Forbidden,
    NotFound,
    Conflict
}

/// <summary>
/// Reddedilen bir işlemi anlatır. <paramref name="code"/> istemcinin ayırt edebileceği sabit bir değerdir,
/// <paramref name="message"/> ise nedeni insana açıklar.
/// </summary>
public class DomainException(ErrorKind kind, string code, string message) : Exception(message)
{
    public ErrorKind Kind { get; } = kind;
    public string Code { get; } = code;
}

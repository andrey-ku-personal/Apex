namespace Apex.Shared.Core.Services;

public interface IDateTime
{
    public System.DateTime GetUtcDate();
}

public class DateTime : IDateTime
{
    public System.DateTime GetUtcDate() => System.DateTime.UtcNow;
}

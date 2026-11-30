namespace Apex.Shared.Core.Extensions;

public static class DateOnlyExtension
{
    public static DateTime ToSpecifiedDateTime(this DateOnly date)
        => DateTime.SpecifyKind(date.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);
}

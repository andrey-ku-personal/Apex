namespace Apex.Portfolio.Features.Shared;

public static class FreeTextExtensions
{
    public static string ToLikePattern(this string freeText)
        => $"%{freeText.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
}

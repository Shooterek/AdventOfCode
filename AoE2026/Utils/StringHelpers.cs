using System.Text.RegularExpressions;

namespace AoE2026.Utils;

public static class StringHelpers
{
    public static string RemoveWhitespaceCharacters(this string value)
    {
        return Regex.Replace(value, @"\s+", "");
    }
}

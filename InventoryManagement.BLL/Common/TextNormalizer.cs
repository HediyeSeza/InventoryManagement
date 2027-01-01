namespace InventoryManagement.BLL.Common;

internal static class TextNormalizer
{
    /// <summary>
    /// Converts Arabic Yeh and Kaf to Persian, trims the text, and reduces repeated spaces to one.
    /// </summary>
    public static string Normalize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        var persianText = text
            .Replace('\u064A', '\u06CC')
            .Replace('\u0649', '\u06CC')
            .Replace('\u0643', '\u06A9');

        return string.Join(' ', persianText.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }
}

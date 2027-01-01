namespace InventoryManagement.DAL.Infrastructure;

/// <summary>
/// Builds SQL that treats Arabic and Persian forms of Yeh and Kaf as the same letter.
/// </summary>
internal static class PersianTextSql
{
    // 1610 and 1609: Arabic Yeh forms, 1740: Persian Yeh, 1603: Arabic Kaf, 1705: Persian Kaf.
    // Pass only fixed column names from code, never user input.
    public static string Normalize(string columnName) =>
        $"REPLACE(REPLACE(REPLACE({columnName}, NCHAR(1610), NCHAR(1740)), NCHAR(1609), NCHAR(1740)), NCHAR(1603), NCHAR(1705))";
}

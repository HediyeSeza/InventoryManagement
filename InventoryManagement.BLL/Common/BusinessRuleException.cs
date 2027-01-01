namespace InventoryManagement.BLL.Common;

/// <summary>
/// Reports a broken business rule. The message is written for the user and can be shown in the UI.
/// </summary>
public sealed class BusinessRuleException : Exception
{
    public BusinessRuleException(string message)
        : base(message)
    {
    }
}

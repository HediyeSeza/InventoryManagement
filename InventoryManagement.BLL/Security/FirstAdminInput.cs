namespace InventoryManagement.BLL.Security;

public sealed record FirstAdminInput(
    string FirstName,
    string LastName,
    string Username,
    string Password,
    string ConfirmPassword)
{
    // The default record text contains every value, including the password.
    public override string ToString() => nameof(FirstAdminInput);
}

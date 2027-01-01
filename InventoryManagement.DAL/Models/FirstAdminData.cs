namespace InventoryManagement.DAL.Models;

public sealed record FirstAdminData(
    string FirstName,
    string LastName,
    string Username,
    string PasswordHash)
{
    // The default record text contains every value, including the password hash.
    public override string ToString() => nameof(FirstAdminData);
}

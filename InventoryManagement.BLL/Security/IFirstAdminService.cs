using InventoryManagement.BLL.Common;

namespace InventoryManagement.BLL.Security;

public interface IFirstAdminService
{
    /// <summary>
    /// Creates the first system administrator. Throws <see cref="BusinessRuleException"/>
    /// when the input is invalid, the setup was completed earlier, or the setup cannot run.
    /// </summary>
    Task CreateAsync(FirstAdminInput admin, CancellationToken cancellationToken = default);
}

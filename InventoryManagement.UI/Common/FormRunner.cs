using InventoryManagement.BLL.Common;

namespace InventoryManagement.UI.Common;

/// <summary>
/// Runs form operations with a wait cursor and shows errors in one consistent way.
/// </summary>
internal static class FormRunner
{
    public static async Task RunAsync(Form form, Func<Task> operation)
    {
        form.UseWaitCursor = true;
        try
        {
            await operation();
        }
        catch (Exception) when (form.IsDisposed)
        {
            // The user closed the form while it was waiting for the database; there is nowhere to show a message.
        }
        catch (BusinessRuleException exception)
        {
            ShowMessage(form, exception.Message, "امکان انجام عملیات نیست", MessageBoxIcon.Warning);
        }
        catch (InvalidOperationException exception)
            when (exception.Message.Contains("INVENTORYMANAGEMENT_SQLSERVER_CONNECTION_STRING", StringComparison.Ordinal))
        {
            ShowMessage(
                form,
                "متغیر محیطی INVENTORYMANAGEMENT_SQLSERVER_CONNECTION_STRING تنظیم نشده است. " +
                "تنظیم اتصال SQL Server را بررسی کنید.",
                "تنظیم اتصال لازم است",
                MessageBoxIcon.Warning);
        }
        catch (Exception)
        {
            ShowMessage(
                form,
                "عملیات انجام نشد. اتصال SQL Server، تنظیم متغیر محیطی و دسترسی پایگاه‌داده را بررسی کنید.",
                "خطا",
                MessageBoxIcon.Error);
        }
        finally
        {
            if (!form.IsDisposed)
            {
                form.UseWaitCursor = false;
            }
        }
    }

    public static void ShowMessage(
        Form form,
        string message,
        string title,
        MessageBoxIcon icon = MessageBoxIcon.Information)
    {
        if (!form.IsDisposed)
        {
            MessageBox.Show(form, message, title, MessageBoxButtons.OK, icon);
        }
    }

    public static bool Confirm(Form form, string message, string title) =>
        MessageBox.Show(
            form,
            message,
            title,
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;
}

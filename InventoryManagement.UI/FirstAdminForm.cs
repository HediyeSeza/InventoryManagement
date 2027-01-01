using InventoryManagement.BLL.Security;
using InventoryManagement.UI.Common;

namespace InventoryManagement.UI;

/// <summary>
/// Creates the first system administrator. DialogResult is OK only after a successful creation.
/// </summary>
public sealed class FirstAdminForm : Form
{
    private readonly IFirstAdminService _firstAdminService;

    private readonly TextBox _firstNameTextBox = new();
    private readonly TextBox _lastNameTextBox = new();
    private readonly TextBox _usernameTextBox = new();
    private readonly TextBox _passwordTextBox = new() { UseSystemPasswordChar = true };
    private readonly TextBox _confirmPasswordTextBox = new() { UseSystemPasswordChar = true };
    private readonly Button _submitButton = UiFactory.CreateButton("ساخت مدیر سیستم", UiFactory.SuccessColor);

    private bool _isSubmitting;

    public FirstAdminForm(IFirstAdminService firstAdminService)
    {
        _firstAdminService = firstAdminService ?? throw new ArgumentNullException(nameof(firstAdminService));

        UiFactory.ConfigureForm(this, "راه‌اندازی اولیه", new Size(820, 420), new Size(760, 420));
        BuildLayout();
        AcceptButton = _submitButton;
        FormClosing += Form_FormClosing;
    }

    private void BuildLayout()
    {
        // The fourth row stays empty and takes the remaining height.
        var fields = UiFactory.CreateFields(4);
        UiFactory.AddTextField(fields, "نام", _firstNameTextBox, 100, 0);
        UiFactory.AddTextField(fields, "نام خانوادگی", _lastNameTextBox, 100, 2);
        UiFactory.AddTextField(fields, "نام کاربری", _usernameTextBox, 50, 0, 1);

        // The boxes accept more than the policy allows, so a long pasted password is reported instead of cut.
        UiFactory.AddTextField(fields, "رمز عبور", _passwordTextBox, 256, 0, 2);
        UiFactory.AddTextField(fields, "تکرار رمز", _confirmPasswordTextBox, 256, 2, 2);

        _submitButton.Width = 160;
        _submitButton.Click += SubmitButton_Click;

        var page = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(18),
            RightToLeft = RightToLeft.Yes,
            BackColor = BackColor
        };
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        page.Controls.Add(
            UiFactory.CreateHeader("ساخت اولین مدیر سیستم", "رمز عبور باید حداقل ۱۰ نویسه و متفاوت با نام کاربری باشد"),
            0,
            0);
        page.Controls.Add(UiFactory.CreateEditor("اطلاعات مدیر سیستم", fields, _submitButton), 0, 1);
        Controls.Add(page);
    }

    private async void SubmitButton_Click(object? sender, EventArgs e)
    {
        if (_isSubmitting)
        {
            return;
        }

        SetSubmitting(true);
        try
        {
            await FormRunner.RunAsync(this, CreateAdminAsync);
        }
        finally
        {
            SetSubmitting(false);
        }
    }

    private async Task CreateAdminAsync()
    {
        await _firstAdminService.CreateAsync(new FirstAdminInput(
            _firstNameTextBox.Text,
            _lastNameTextBox.Text,
            _usernameTextBox.Text,
            _passwordTextBox.Text,
            _confirmPasswordTextBox.Text));

        _passwordTextBox.Clear();
        _confirmPasswordTextBox.Clear();
        FormRunner.ShowMessage(
            this,
            "مدیر سیستم با موفقیت ساخته شد. از این پس با همین نام کاربری و رمز وارد شوید.",
            "راه‌اندازی موفق");

        _isSubmitting = false;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void Form_FormClosing(object? sender, FormClosingEventArgs e)
    {
        // Keep the form open until the result is known.
        if (_isSubmitting && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
        }
    }

    private void SetSubmitting(bool isSubmitting)
    {
        _isSubmitting = isSubmitting;
        if (!IsDisposed)
        {
            _submitButton.Enabled = !isSubmitting;
        }
    }
}

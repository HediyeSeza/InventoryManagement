using InventoryManagement.BLL.Units;
using InventoryManagement.UI.Common;

namespace InventoryManagement.UI;

public sealed class UnitsForm : Form
{
    private readonly IUnitService _unitService;

    private readonly TextBox _searchTextBox = new();
    private readonly TextBox _nameTextBox = new();
    private readonly TextBox _symbolTextBox = new();
    private readonly DataGridView _grid = new();
    private readonly Button _saveButton = UiFactory.CreateButton(NewItemText, UiFactory.SuccessColor);
    private readonly Button _statusButton = UiFactory.CreateButton(DeactivateText, UiFactory.DangerColor);

    private const string NewItemText = "ثبت واحد";
    private const string SaveChangesText = "ذخیره تغییرات";
    private const string DeactivateText = "غیرفعال‌کردن";
    private const string ActivateText = "فعال‌کردن";

    // Null means that the editor is ready for a new unit.
    private UnitDto? _selectedUnit;
    private bool _ignoreSelection;

    public UnitsForm(IUnitService unitService)
    {
        _unitService = unitService ?? throw new ArgumentNullException(nameof(unitService));

        UiFactory.ConfigureForm(this, "مدیریت واحدها", new Size(1000, 680), new Size(900, 560));
        Controls.Add(UiFactory.CreatePage(BuildHeader(), BuildEditor(), 142, BuildGrid()));
        Load += Form_Load;
    }

    private Control BuildHeader()
    {
        var searchButton = UiFactory.CreateButton("جست‌وجو", UiFactory.PrimaryColor);
        searchButton.Click += SearchButton_Click;
        var showAllButton = UiFactory.CreateButton("نمایش همه", UiFactory.NeutralColor);
        showAllButton.Click += ShowAllButton_Click;
        _searchTextBox.KeyDown += SearchTextBox_KeyDown;

        var header = UiFactory.CreateHeader("مدیریت واحدها", "افزودن، ویرایش و جست‌وجوی واحدها");
        header.Controls.Add(UiFactory.CreateSearchPanel(
            _searchTextBox,
            "جست‌وجو با نام یا نماد",
            searchButton,
            showAllButton));
        return header;
    }

    private Control BuildEditor()
    {
        var fields = UiFactory.CreateFields();
        UiFactory.AddTextField(fields, "نام واحد", _nameTextBox, 50, 0);
        UiFactory.AddTextField(fields, "نماد واحد", _symbolTextBox, 20, 2);

        var newButton = UiFactory.CreateButton("واحد جدید", UiFactory.NeutralColor);
        newButton.Click += NewButton_Click;
        _saveButton.Click += SaveButton_Click;
        _statusButton.Enabled = false;
        _statusButton.Click += StatusButton_Click;

        return UiFactory.CreateEditor("اطلاعات واحد", fields, _statusButton, _saveButton, newButton);
    }

    private Control BuildGrid()
    {
        var panel = UiFactory.CreateGridPanel(
            _grid,
            Font,
            UiFactory.CreateTextColumn(nameof(UnitDto.UnitName), "نام واحد", 130),
            UiFactory.CreateTextColumn(nameof(UnitDto.UnitSymbol), "نماد واحد", 100),
            UiFactory.CreateActiveColumn(nameof(UnitDto.IsActive)));
        _grid.SelectionChanged += Grid_SelectionChanged;
        return panel;
    }

    private async void Form_Load(object? sender, EventArgs e) =>
        await FormRunner.RunAsync(this, LoadItemsAsync);

    private async void SearchButton_Click(object? sender, EventArgs e) =>
        await FormRunner.RunAsync(this, LoadItemsAsync);

    private async void SearchTextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        e.SuppressKeyPress = true;
        await FormRunner.RunAsync(this, LoadItemsAsync);
    }

    private async void ShowAllButton_Click(object? sender, EventArgs e)
    {
        _searchTextBox.Clear();
        await FormRunner.RunAsync(this, LoadItemsAsync);
    }

    private void NewButton_Click(object? sender, EventArgs e) => ClearEditor();

    private async void SaveButton_Click(object? sender, EventArgs e) =>
        await FormRunner.RunAsync(this, SaveAsync);

    private async void StatusButton_Click(object? sender, EventArgs e) =>
        await FormRunner.RunAsync(this, ChangeStatusAsync);

    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (_ignoreSelection || _grid.CurrentRow?.DataBoundItem is not UnitDto unit)
        {
            return;
        }

        _selectedUnit = unit;
        _nameTextBox.Text = unit.UnitName;
        _symbolTextBox.Text = unit.UnitSymbol;
        _saveButton.Text = SaveChangesText;
        _statusButton.Text = unit.IsActive ? DeactivateText : ActivateText;
        _statusButton.BackColor = unit.IsActive ? UiFactory.DangerColor : UiFactory.SuccessColor;
        _statusButton.Enabled = true;
    }

    private async Task LoadItemsAsync()
    {
        var searchText = _searchTextBox.Text.Trim();
        var items = searchText.Length == 0
            ? await _unitService.GetAllAsync()
            : await _unitService.SearchAsync(searchText);

        _ignoreSelection = true;
        try
        {
            _grid.DataSource = items.ToList();
        }
        finally
        {
            _ignoreSelection = false;
        }

        ClearEditor();
    }

    private async Task SaveAsync()
    {
        if (!ValidateEditor())
        {
            return;
        }

        var input = new UnitInput(_nameTextBox.Text, _symbolTextBox.Text);
        if (_selectedUnit is { } selected)
        {
            await _unitService.UpdateAsync(selected.UnitId, input);
            FormRunner.ShowMessage(this, "تغییرات واحد ذخیره شد.", "ذخیره موفق");
        }
        else
        {
            await _unitService.AddAsync(input);
            FormRunner.ShowMessage(this, "واحد با موفقیت ثبت شد.", "ثبت موفق");
        }

        await LoadItemsAsync();
    }

    private async Task ChangeStatusAsync()
    {
        if (_selectedUnit is not { } selected)
        {
            return;
        }

        if (selected.IsActive)
        {
            if (!FormRunner.Confirm(
                this,
                $"واحد «{selected.UnitName}» غیرفعال شود؟ اطلاعات آن حذف نخواهد شد.",
                "تأیید غیرفعال‌سازی"))
            {
                return;
            }

            await _unitService.DeactivateAsync(selected.UnitId);
            FormRunner.ShowMessage(this, "واحد غیرفعال شد؛ اطلاعات آن حذف نشده است.", "عملیات موفق");
        }
        else
        {
            await _unitService.ActivateAsync(selected.UnitId);
            FormRunner.ShowMessage(this, "واحد دوباره فعال شد.", "عملیات موفق");
        }

        await LoadItemsAsync();
    }

    private bool ValidateEditor()
    {
        if (string.IsNullOrWhiteSpace(_nameTextBox.Text))
        {
            FormRunner.ShowMessage(this, "نام واحد را وارد کنید.", "ورودی نامعتبر");
            _nameTextBox.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(_symbolTextBox.Text))
        {
            FormRunner.ShowMessage(this, "نماد واحد را وارد کنید.", "ورودی نامعتبر");
            _symbolTextBox.Focus();
            return false;
        }

        return true;
    }

    private void ClearEditor()
    {
        // Clearing the grid raises SelectionChanged; ignore it so the previous unit is not loaded back.
        _ignoreSelection = true;
        try
        {
            _nameTextBox.Focus();
            _grid.ClearSelection();
            _grid.CurrentCell = null;
        }
        finally
        {
            _ignoreSelection = false;
        }

        _selectedUnit = null;
        _nameTextBox.Clear();
        _symbolTextBox.Clear();
        _saveButton.Text = NewItemText;
        _statusButton.Text = DeactivateText;
        _statusButton.BackColor = UiFactory.DangerColor;
        _statusButton.Enabled = false;
    }
}

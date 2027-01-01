using InventoryManagement.BLL.Categories;
using InventoryManagement.UI.Common;

namespace InventoryManagement.UI;

public sealed class CategoriesForm : Form
{
    private readonly ICategoryService _categoryService;

    private readonly TextBox _searchTextBox = new();
    private readonly TextBox _nameTextBox = new();
    private readonly TextBox _descriptionTextBox = new();
    private readonly DataGridView _grid = new();
    private readonly Button _saveButton = UiFactory.CreateButton(NewItemText, UiFactory.SuccessColor);
    private readonly Button _statusButton = UiFactory.CreateButton(DeactivateText, UiFactory.DangerColor);

    private const string NewItemText = "ثبت دسته‌بندی";
    private const string SaveChangesText = "ذخیره تغییرات";
    private const string DeactivateText = "غیرفعال‌کردن";
    private const string ActivateText = "فعال‌کردن";

    // Null means that the editor is ready for a new category.
    private CategoryDto? _selectedCategory;
    private bool _ignoreSelection;

    public CategoriesForm(ICategoryService categoryService)
    {
        _categoryService = categoryService ?? throw new ArgumentNullException(nameof(categoryService));

        UiFactory.ConfigureForm(this, "مدیریت دسته‌بندی‌ها", new Size(1000, 680), new Size(900, 560));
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

        var header = UiFactory.CreateHeader("مدیریت دسته‌بندی‌ها", "افزودن، ویرایش و جست‌وجوی دسته‌بندی‌ها");
        header.Controls.Add(UiFactory.CreateSearchPanel(
            _searchTextBox,
            "جست‌وجو با نام یا توضیحات",
            searchButton,
            showAllButton));
        return header;
    }

    private Control BuildEditor()
    {
        var fields = UiFactory.CreateFields();
        UiFactory.AddTextField(fields, "نام دسته‌بندی", _nameTextBox, 100, 0);
        UiFactory.AddTextField(fields, "توضیحات", _descriptionTextBox, 500, 2);

        var newButton = UiFactory.CreateButton("دسته‌بندی جدید", UiFactory.NeutralColor);
        newButton.Click += NewButton_Click;
        _saveButton.Click += SaveButton_Click;
        _statusButton.Enabled = false;
        _statusButton.Click += StatusButton_Click;

        return UiFactory.CreateEditor("اطلاعات دسته‌بندی", fields, _statusButton, _saveButton, newButton);
    }

    private Control BuildGrid()
    {
        var panel = UiFactory.CreateGridPanel(
            _grid,
            Font,
            UiFactory.CreateTextColumn(nameof(CategoryDto.CategoryName), "نام دسته‌بندی", 100),
            UiFactory.CreateTextColumn(nameof(CategoryDto.Description), "توضیحات", 160),
            UiFactory.CreateActiveColumn(nameof(CategoryDto.IsActive)));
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
        if (_ignoreSelection || _grid.CurrentRow?.DataBoundItem is not CategoryDto category)
        {
            return;
        }

        _selectedCategory = category;
        _nameTextBox.Text = category.CategoryName;
        _descriptionTextBox.Text = category.Description ?? string.Empty;
        _saveButton.Text = SaveChangesText;
        _statusButton.Text = category.IsActive ? DeactivateText : ActivateText;
        _statusButton.BackColor = category.IsActive ? UiFactory.DangerColor : UiFactory.SuccessColor;
        _statusButton.Enabled = true;
    }

    private async Task LoadItemsAsync()
    {
        var searchText = _searchTextBox.Text.Trim();
        var items = searchText.Length == 0
            ? await _categoryService.GetAllAsync()
            : await _categoryService.SearchAsync(searchText);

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

        var input = new CategoryInput(_nameTextBox.Text, _descriptionTextBox.Text);
        if (_selectedCategory is { } selected)
        {
            await _categoryService.UpdateAsync(selected.CategoryId, input);
            FormRunner.ShowMessage(this, "تغییرات دسته‌بندی ذخیره شد.", "ذخیره موفق");
        }
        else
        {
            await _categoryService.AddAsync(input);
            FormRunner.ShowMessage(this, "دسته‌بندی با موفقیت ثبت شد.", "ثبت موفق");
        }

        await LoadItemsAsync();
    }

    private async Task ChangeStatusAsync()
    {
        if (_selectedCategory is not { } selected)
        {
            return;
        }

        if (selected.IsActive)
        {
            if (!FormRunner.Confirm(
                this,
                $"دسته‌بندی «{selected.CategoryName}» غیرفعال شود؟ اطلاعات آن حذف نخواهد شد.",
                "تأیید غیرفعال‌سازی"))
            {
                return;
            }

            await _categoryService.DeactivateAsync(selected.CategoryId);
            FormRunner.ShowMessage(this, "دسته‌بندی غیرفعال شد؛ اطلاعات آن حذف نشده است.", "عملیات موفق");
        }
        else
        {
            await _categoryService.ActivateAsync(selected.CategoryId);
            FormRunner.ShowMessage(this, "دسته‌بندی دوباره فعال شد.", "عملیات موفق");
        }

        await LoadItemsAsync();
    }

    private bool ValidateEditor()
    {
        if (string.IsNullOrWhiteSpace(_nameTextBox.Text))
        {
            FormRunner.ShowMessage(this, "نام دسته‌بندی را وارد کنید.", "ورودی نامعتبر");
            _nameTextBox.Focus();
            return false;
        }

        return true;
    }

    private void ClearEditor()
    {
        // Clearing the grid raises SelectionChanged; ignore it so the previous category is not loaded back.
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

        _selectedCategory = null;
        _nameTextBox.Clear();
        _descriptionTextBox.Clear();
        _saveButton.Text = NewItemText;
        _statusButton.Text = DeactivateText;
        _statusButton.BackColor = UiFactory.DangerColor;
        _statusButton.Enabled = false;
    }
}

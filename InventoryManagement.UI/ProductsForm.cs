using InventoryManagement.BLL.Products;

namespace InventoryManagement.UI;

public sealed class ProductsForm : Form
{
    private readonly IProductService _productService;
    private readonly IProductLookupService _lookupService;

    private readonly TextBox _searchTextBox = new();
    private readonly DataGridView _productsGrid = new();
    private readonly TextBox _productCodeTextBox = new();
    private readonly TextBox _productNameTextBox = new();
    private readonly ComboBox _categoryComboBox = new();
    private readonly ComboBox _unitComboBox = new();
    private readonly NumericUpDown _minimumStockNumeric = new();
    private readonly TextBox _descriptionTextBox = new();
    private readonly Button _saveButton = new();
    private readonly Button _deactivateButton = new();

    private int? _editingProductId;
    private bool _bindingProducts;

    public ProductsForm(IProductService productService, IProductLookupService lookupService)
    {
        _productService = productService ?? throw new ArgumentNullException(nameof(productService));
        _lookupService = lookupService ?? throw new ArgumentNullException(nameof(lookupService));

        Text = "مدیریت کالاها";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(900, 640);
        Size = new Size(1120, 760);
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(245, 247, 250);

        BuildLayout();
        Load += ProductsForm_Load;
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(18),
            RightToLeft = RightToLeft.Yes,
            BackColor = BackColor
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 225));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        root.Controls.Add(BuildHeader(), 0, 0);
        root.Controls.Add(BuildEditor(), 0, 1);
        root.Controls.Add(BuildGrid(), 0, 2);
        Controls.Add(root);
    }

    private Control BuildHeader()
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = BackColor };
        var title = new Label
        {
            Text = "مدیریت کالاها",
            Font = new Font("Segoe UI", 19F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(0, 0),
            ForeColor = Color.FromArgb(31, 41, 55)
        };
        var subtitle = new Label
        {
            Text = "افزودن، ویرایش و جست‌وجوی اطلاعات کالا",
            AutoSize = true,
            Location = new Point(2, 38),
            ForeColor = Color.FromArgb(100, 116, 139)
        };

        var searchPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 505,
            Height = 42,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Padding = new Padding(0, 5, 0, 0),
            BackColor = BackColor
        };

        _searchTextBox.Width = 230;
        _searchTextBox.Height = 32;
        _searchTextBox.PlaceholderText = "جست‌وجو با کد یا نام کالا";
        _searchTextBox.TextAlign = HorizontalAlignment.Right;
        _searchTextBox.KeyDown += SearchTextBox_KeyDown;

        var searchButton = CreateButton("جست‌وجو", Color.FromArgb(37, 99, 235));
        searchButton.Click += SearchButton_Click;
        var clearSearchButton = CreateButton("نمایش همه", Color.FromArgb(100, 116, 139));
        clearSearchButton.Click += ClearSearchButton_Click;

        searchPanel.Controls.Add(clearSearchButton);
        searchPanel.Controls.Add(searchButton);
        searchPanel.Controls.Add(_searchTextBox);

        panel.Controls.Add(title);
        panel.Controls.Add(subtitle);
        panel.Controls.Add(searchPanel);
        return panel;
    }

    private Control BuildEditor()
    {
        var group = new GroupBox
        {
            Text = "اطلاعات کالا",
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ForeColor = Color.FromArgb(51, 65, 85),
            BackColor = Color.White
        };

        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 3,
            Padding = new Padding(4),
            RightToLeft = RightToLeft.Yes,
            BackColor = Color.White
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        ConfigureInput(_productCodeTextBox, 50);
        ConfigureInput(_productNameTextBox, 150);
        ConfigureComboBox(_categoryComboBox);
        ConfigureComboBox(_unitComboBox);

        _minimumStockNumeric.Dock = DockStyle.Fill;
        _minimumStockNumeric.DecimalPlaces = 3;
        _minimumStockNumeric.Maximum = 999_999_999_999_999.999m;
        _minimumStockNumeric.Minimum = 0;
        _minimumStockNumeric.Increment = 0.001m;
        _minimumStockNumeric.ThousandsSeparator = true;
        _minimumStockNumeric.TextAlign = HorizontalAlignment.Right;

        _descriptionTextBox.Dock = DockStyle.Fill;
        _descriptionTextBox.Multiline = true;
        _descriptionTextBox.MaxLength = 500;
        _descriptionTextBox.ScrollBars = ScrollBars.Vertical;

        AddField(fields, "کد کالا", _productCodeTextBox, 0, 0);
        AddField(fields, "نام کالا", _productNameTextBox, 0, 2);
        AddField(fields, "دسته‌بندی", _categoryComboBox, 1, 0);
        AddField(fields, "واحد", _unitComboBox, 1, 2);
        AddField(fields, "حداقل موجودی", _minimumStockNumeric, 2, 0);
        AddField(fields, "توضیحات", _descriptionTextBox, 2, 2);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 48,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Padding = new Padding(0, 5, 0, 0),
            BackColor = Color.White
        };

        var newButton = CreateButton("کالای جدید", Color.FromArgb(100, 116, 139));
        newButton.Click += NewButton_Click;
        _saveButton.Text = "ثبت کالای جدید";
        StyleButton(_saveButton, Color.FromArgb(22, 163, 74));
        _saveButton.Click += SaveButton_Click;
        _deactivateButton.Text = "غیرفعال‌کردن";
        StyleButton(_deactivateButton, Color.FromArgb(220, 38, 38));
        _deactivateButton.Enabled = false;
        _deactivateButton.Click += DeactivateButton_Click;

        actions.Controls.Add(_deactivateButton);
        actions.Controls.Add(_saveButton);
        actions.Controls.Add(newButton);
        group.Controls.Add(fields);
        group.Controls.Add(actions);
        return group;
    }

    private Control BuildGrid()
    {
        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0), BackColor = BackColor };
        _productsGrid.Dock = DockStyle.Fill;
        _productsGrid.AutoGenerateColumns = false;
        _productsGrid.AllowUserToAddRows = false;
        _productsGrid.AllowUserToDeleteRows = false;
        _productsGrid.AllowUserToResizeRows = false;
        _productsGrid.MultiSelect = false;
        _productsGrid.ReadOnly = true;
        _productsGrid.RowHeadersVisible = false;
        _productsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _productsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _productsGrid.BackgroundColor = Color.White;
        _productsGrid.BorderStyle = BorderStyle.None;
        _productsGrid.EnableHeadersVisualStyles = false;
        _productsGrid.ColumnHeadersHeight = 42;
        _productsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(226, 232, 240);
        _productsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
        _productsGrid.ColumnHeadersDefaultCellStyle.Font = new Font(Font, FontStyle.Bold);
        _productsGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        _productsGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
        _productsGrid.RowTemplate.Height = 34;
        _productsGrid.RightToLeft = RightToLeft.Yes;
        _productsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ProductDto.ProductCode),
            HeaderText = "کد کالا",
            FillWeight = 75
        });
        _productsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ProductDto.ProductName),
            HeaderText = "نام کالا",
            FillWeight = 150
        });
        _productsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ProductDto.CategoryName),
            HeaderText = "دسته‌بندی",
            FillWeight = 100
        });
        _productsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ProductDto.UnitName),
            HeaderText = "واحد",
            FillWeight = 70
        });
        _productsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ProductDto.MinStockLevel),
            HeaderText = "حداقل موجودی",
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N3" },
            FillWeight = 90
        });
        _productsGrid.Columns.Add(new DataGridViewCheckBoxColumn
        {
            DataPropertyName = nameof(ProductDto.IsActive),
            HeaderText = "فعال",
            FillWeight = 55
        });
        _productsGrid.SelectionChanged += ProductsGrid_SelectionChanged;

        panel.Controls.Add(_productsGrid);
        return panel;
    }

    private async void ProductsForm_Load(object? sender, EventArgs e)
    {
        await RunSafelyAsync(async () =>
        {
            var categoriesTask = _lookupService.GetCategoriesAsync();
            var unitsTask = _lookupService.GetUnitsAsync();
            await Task.WhenAll(categoriesTask, unitsTask);

            _categoryComboBox.DataSource = (await categoriesTask).ToList();
            _categoryComboBox.DisplayMember = nameof(CategoryOption.CategoryName);
            _categoryComboBox.ValueMember = nameof(CategoryOption.CategoryId);
            _unitComboBox.DataSource = (await unitsTask).ToList();
            _unitComboBox.DisplayMember = nameof(UnitOption.DisplayName);
            _unitComboBox.ValueMember = nameof(UnitOption.UnitId);

            await LoadProductsAsync();
        });
    }

    private async void SearchButton_Click(object? sender, EventArgs e) =>
        await RunSafelyAsync(LoadProductsAsync);

    private async void SearchTextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        e.SuppressKeyPress = true;
        await RunSafelyAsync(LoadProductsAsync);
    }

    private async void ClearSearchButton_Click(object? sender, EventArgs e)
    {
        _searchTextBox.Clear();
        await RunSafelyAsync(LoadProductsAsync);
    }

    private void NewButton_Click(object? sender, EventArgs e) => ClearEditor();

    private async void SaveButton_Click(object? sender, EventArgs e) =>
        await RunSafelyAsync(SaveProductAsync);

    private async void DeactivateButton_Click(object? sender, EventArgs e) =>
        await RunSafelyAsync(DeactivateProductAsync);

    private void ProductsGrid_SelectionChanged(object? sender, EventArgs e)
    {
        if (_bindingProducts || _productsGrid.CurrentRow?.DataBoundItem is not ProductDto product)
        {
            return;
        }

        _editingProductId = product.ProductId;
        _productCodeTextBox.Text = product.ProductCode;
        _productNameTextBox.Text = product.ProductName;
        _categoryComboBox.SelectedValue = product.CategoryId;
        _unitComboBox.SelectedValue = product.UnitId;
        _minimumStockNumeric.Value = Math.Clamp(
            product.MinStockLevel,
            _minimumStockNumeric.Minimum,
            _minimumStockNumeric.Maximum);
        _descriptionTextBox.Text = product.Description ?? string.Empty;
        _saveButton.Text = "ذخیره تغییرات";
        _deactivateButton.Enabled = product.IsActive;
    }

    private async Task LoadProductsAsync()
    {
        var searchText = _searchTextBox.Text.Trim();
        var products = string.IsNullOrEmpty(searchText)
            ? await _productService.GetAllAsync()
            : await _productService.SearchAsync(searchText);

        _bindingProducts = true;
        try
        {
            _productsGrid.DataSource = products.ToList();
            _productsGrid.ClearSelection();
            _productsGrid.CurrentCell = null;
        }
        finally
        {
            _bindingProducts = false;
        }

        ClearEditor();
    }

    private async Task SaveProductAsync()
    {
        if (!ValidateEditor(out var categoryId, out var unitId))
        {
            return;
        }

        var product = new ProductInput(
            _productCodeTextBox.Text,
            _productNameTextBox.Text,
            categoryId,
            unitId,
            _descriptionTextBox.Text,
            _minimumStockNumeric.Value);

        if (_editingProductId is int productId)
        {
            var updated = await _productService.UpdateAsync(productId, product);
            if (!updated)
            {
                ShowMessage("کالای انتخاب‌شده پیدا نشد. فهرست را تازه‌سازی کنید.", "اطلاعات کالا");
                await LoadProductsAsync();
                return;
            }

            ShowMessage("تغییرات کالا ذخیره شد.", "ذخیره موفق");
        }
        else
        {
            await _productService.AddAsync(product);
            ShowMessage("کالا با موفقیت ثبت شد.", "ثبت موفق");
        }

        await LoadProductsAsync();
    }

    private async Task DeactivateProductAsync()
    {
        if (_editingProductId is not int productId)
        {
            ShowMessage("ابتدا یک کالا را از فهرست انتخاب کنید.", "انتخاب کالا");
            return;
        }

        var answer = MessageBox.Show(
            this,
            "کالای انتخاب‌شده غیرفعال شود؟ اطلاعات آن حذف نخواهد شد.",
            "تأیید غیرفعال‌سازی",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (answer != DialogResult.Yes)
        {
            return;
        }

        var deactivated = await _productService.DeactivateAsync(productId);
        if (!deactivated)
        {
            ShowMessage("کالای انتخاب‌شده پیدا نشد. فهرست را تازه‌سازی کنید.", "اطلاعات کالا");
        }
        else
        {
            ShowMessage("کالا غیرفعال شد؛ اطلاعات آن حذف نشده است.", "عملیات موفق");
        }

        await LoadProductsAsync();
    }

    private bool ValidateEditor(out int categoryId, out int unitId)
    {
        categoryId = 0;
        unitId = 0;

        if (string.IsNullOrWhiteSpace(_productCodeTextBox.Text))
        {
            ShowMessage("کد کالا را وارد کنید.", "ورودی نامعتبر");
            _productCodeTextBox.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(_productNameTextBox.Text))
        {
            ShowMessage("نام کالا را وارد کنید.", "ورودی نامعتبر");
            _productNameTextBox.Focus();
            return false;
        }

        if (_categoryComboBox.SelectedValue is not int selectedCategoryId)
        {
            ShowMessage("یک دسته‌بندی انتخاب کنید.", "ورودی نامعتبر");
            _categoryComboBox.Focus();
            return false;
        }

        if (_unitComboBox.SelectedValue is not int selectedUnitId)
        {
            ShowMessage("یک واحد انتخاب کنید.", "ورودی نامعتبر");
            _unitComboBox.Focus();
            return false;
        }

        categoryId = selectedCategoryId;
        unitId = selectedUnitId;
        return true;
    }

    private void ClearEditor()
    {
        _editingProductId = null;
        _productCodeTextBox.Clear();
        _productNameTextBox.Clear();
        _descriptionTextBox.Clear();
        _minimumStockNumeric.Value = 0;
        _categoryComboBox.SelectedIndex = -1;
        _unitComboBox.SelectedIndex = -1;
        _saveButton.Text = "ثبت کالای جدید";
        _deactivateButton.Enabled = false;

        // Clearing the grid raises SelectionChanged; suppress it so the previous product is not loaded back.
        var wasBindingProducts = _bindingProducts;
        _bindingProducts = true;
        try
        {
            _productsGrid.ClearSelection();
            _productsGrid.CurrentCell = null;
        }
        finally
        {
            _bindingProducts = wasBindingProducts;
        }

        _productCodeTextBox.Focus();
    }

    private async Task RunSafelyAsync(Func<Task> operation)
    {
        UseWaitCursor = true;
        try
        {
            await operation();
        }
        catch (InvalidOperationException exception)
            when (exception.Message.Contains("INVENTORYMANAGEMENT_SQLSERVER_CONNECTION_STRING", StringComparison.Ordinal))
        {
            ShowMessage(
                "متغیر محیطی INVENTORYMANAGEMENT_SQLSERVER_CONNECTION_STRING تنظیم نشده است. " +
                "تنظیم اتصال SQL Server را بررسی کنید.",
                "تنظیم اتصال لازم است",
                MessageBoxIcon.Warning);
        }
        catch (Exception exception)
        {
            var message = exception is ArgumentException
                ? exception.Message
                : "عملیات انجام نشد. اتصال SQL Server، تنظیم متغیر محیطی و دسترسی پایگاه‌داده را بررسی کنید.";
            ShowMessage(message, "خطا", MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private static void ConfigureInput(TextBox textBox, int maxLength)
    {
        textBox.Dock = DockStyle.Fill;
        textBox.MaxLength = maxLength;
        textBox.TextAlign = HorizontalAlignment.Right;
    }

    private static void ConfigureComboBox(ComboBox comboBox)
    {
        comboBox.Dock = DockStyle.Fill;
        comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBox.RightToLeft = RightToLeft.Yes;
    }

    private static void AddField(
        TableLayoutPanel layout,
        string labelText,
        Control control,
        int row,
        int firstColumn)
    {
        var label = new Label
        {
            Text = labelText,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            AutoSize = false,
            ForeColor = Color.FromArgb(51, 65, 85)
        };

        layout.Controls.Add(label, firstColumn, row);
        layout.Controls.Add(control, firstColumn + 1, row);
    }

    private static Button CreateButton(string text, Color color)
    {
        var button = new Button { Text = text };
        StyleButton(button, color);
        return button;
    }

    private static void StyleButton(Button button, Color color)
    {
        button.Width = 126;
        button.Height = 34;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = color;
        button.ForeColor = Color.White;
        button.Cursor = Cursors.Hand;
        button.Margin = new Padding(5, 2, 5, 2);
    }

    private void ShowMessage(string message, string title, MessageBoxIcon icon = MessageBoxIcon.Information)
    {
        // The form can be closed from MainForm while a database operation is still waiting.
        if (!IsDisposed)
        {
            MessageBox.Show(this, message, title, MessageBoxButtons.OK, icon);
        }
    }
}

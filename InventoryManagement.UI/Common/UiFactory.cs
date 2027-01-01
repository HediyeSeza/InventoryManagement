namespace InventoryManagement.UI.Common;

/// <summary>
/// Creates controls that follow the visual style of ProductsForm.
/// </summary>
internal static class UiFactory
{
    public static readonly Color PageColor = Color.FromArgb(245, 247, 250);
    public static readonly Color PrimaryColor = Color.FromArgb(37, 99, 235);
    public static readonly Color NeutralColor = Color.FromArgb(100, 116, 139);
    public static readonly Color SuccessColor = Color.FromArgb(22, 163, 74);
    public static readonly Color DangerColor = Color.FromArgb(220, 38, 38);

    private static readonly Color HeadingColor = Color.FromArgb(31, 41, 55);
    private static readonly Color LabelColor = Color.FromArgb(51, 65, 85);
    private static readonly Color GridTextColor = Color.FromArgb(30, 41, 59);

    public static void ConfigureForm(Form form, string title, Size size, Size minimumSize)
    {
        form.Text = title;
        form.StartPosition = FormStartPosition.CenterScreen;
        form.MinimumSize = minimumSize;
        form.Size = size;
        form.RightToLeft = RightToLeft.Yes;
        form.RightToLeftLayout = true;
        form.Font = new Font("Segoe UI", 10F);
        form.BackColor = PageColor;
    }

    public static TableLayoutPanel CreatePage(Control header, Control editor, int editorHeight, Control grid)
    {
        var page = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(18),
            RightToLeft = RightToLeft.Yes,
            BackColor = PageColor
        };
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, editorHeight));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        page.Controls.Add(header, 0, 0);
        page.Controls.Add(editor, 0, 1);
        page.Controls.Add(grid, 0, 2);
        return page;
    }

    public static Panel CreateHeader(string title, string subtitle)
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = PageColor };
        panel.Controls.Add(new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 19F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(0, 0),
            ForeColor = HeadingColor
        });
        panel.Controls.Add(new Label
        {
            Text = subtitle,
            AutoSize = true,
            Location = new Point(2, 38),
            ForeColor = NeutralColor
        });
        return panel;
    }

    public static Control CreateSearchPanel(TextBox searchTextBox, string placeholder, Button searchButton, Button showAllButton)
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 505,
            Height = 42,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Padding = new Padding(0, 5, 0, 0),
            BackColor = PageColor
        };

        searchTextBox.Width = 230;
        searchTextBox.Height = 32;
        searchTextBox.MaxLength = 100;
        searchTextBox.PlaceholderText = placeholder;
        searchTextBox.TextAlign = HorizontalAlignment.Right;

        panel.Controls.Add(showAllButton);
        panel.Controls.Add(searchButton);
        panel.Controls.Add(searchTextBox);
        return panel;
    }

    public static Control CreateEditor(string title, TableLayoutPanel fields, params Button[] buttons)
    {
        var group = new GroupBox
        {
            Text = title,
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ForeColor = LabelColor,
            BackColor = Color.White
        };
        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 48,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Padding = new Padding(0, 5, 0, 0),
            BackColor = Color.White
        };
        actions.Controls.AddRange(buttons);
        group.Controls.Add(fields);
        group.Controls.Add(actions);
        return group;
    }

    /// <summary>
    /// Creates a grid of label and input pairs: two pairs in each row.
    /// </summary>
    public static TableLayoutPanel CreateFields(int rowCount = 1)
    {
        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = rowCount,
            Padding = new Padding(4),
            RightToLeft = RightToLeft.Yes,
            BackColor = Color.White
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        for (var row = 0; row < rowCount; row++)
        {
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        }

        return fields;
    }

    public static void AddTextField(
        TableLayoutPanel fields,
        string labelText,
        TextBox textBox,
        int maxLength,
        int firstColumn,
        int row = 0)
    {
        var label = new Label
        {
            Text = labelText,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            AutoSize = false,
            ForeColor = LabelColor
        };
        textBox.Dock = DockStyle.Fill;
        textBox.MaxLength = maxLength;
        textBox.TextAlign = HorizontalAlignment.Right;

        fields.Controls.Add(label, firstColumn, row);
        fields.Controls.Add(textBox, firstColumn + 1, row);
    }

    public static Button CreateButton(string text, Color color)
    {
        var button = new Button
        {
            Text = text,
            Width = 126,
            Height = 34,
            FlatStyle = FlatStyle.Flat,
            BackColor = color,
            ForeColor = Color.White,
            Cursor = Cursors.Hand,
            Margin = new Padding(5, 2, 5, 2)
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    public static Control CreateGridPanel(DataGridView grid, Font font, params DataGridViewColumn[] columns)
    {
        grid.Dock = DockStyle.Fill;
        grid.AutoGenerateColumns = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersHeight = 42;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(226, 232, 240);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = GridTextColor;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font(font, FontStyle.Bold);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        grid.DefaultCellStyle.SelectionForeColor = GridTextColor;
        grid.RowTemplate.Height = 34;
        grid.RightToLeft = RightToLeft.Yes;
        foreach (var column in columns)
        {
            grid.Columns.Add(column);
        }

        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0), BackColor = PageColor };
        panel.Controls.Add(grid);
        return panel;
    }

    public static DataGridViewColumn CreateTextColumn(string propertyName, string header, float fillWeight) =>
        new DataGridViewTextBoxColumn
        {
            DataPropertyName = propertyName,
            HeaderText = header,
            FillWeight = fillWeight
        };

    public static DataGridViewColumn CreateActiveColumn(string propertyName) =>
        new DataGridViewCheckBoxColumn
        {
            DataPropertyName = propertyName,
            HeaderText = "فعال",
            FillWeight = 55
        };
}

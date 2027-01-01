using InventoryManagement.BLL.Categories;
using InventoryManagement.BLL.Products;
using InventoryManagement.BLL.Units;
using InventoryManagement.UI.Common;

namespace InventoryManagement.UI;

/// <summary>
/// Start page of the application. Each section opens in its own window.
/// </summary>
public sealed class MainForm : Form
{
    private readonly IProductService _productService;
    private readonly IProductLookupService _productLookupService;
    private readonly ICategoryService _categoryService;
    private readonly IUnitService _unitService;

    public MainForm(
        IProductService productService,
        IProductLookupService productLookupService,
        ICategoryService categoryService,
        IUnitService unitService)
    {
        _productService = productService ?? throw new ArgumentNullException(nameof(productService));
        _productLookupService = productLookupService ?? throw new ArgumentNullException(nameof(productLookupService));
        _categoryService = categoryService ?? throw new ArgumentNullException(nameof(categoryService));
        _unitService = unitService ?? throw new ArgumentNullException(nameof(unitService));

        UiFactory.ConfigureForm(this, "سامانه مدیریت موجودی", new Size(760, 360), new Size(700, 320));
        BuildLayout();
    }

    private void BuildLayout()
    {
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

        var sections = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 110,
            ColumnCount = 3,
            RowCount = 1,
            RightToLeft = RightToLeft.Yes,
            BackColor = BackColor
        };
        for (var column = 0; column < 3; column++)
        {
            sections.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 3));
        }

        // A new window is created each time, so ProductsForm always loads the latest active categories and units.
        AddSection(sections, 0, "کالاها", () => new ProductsForm(_productService, _productLookupService));
        AddSection(sections, 1, "دسته‌بندی‌ها", () => new CategoriesForm(_categoryService));
        AddSection(sections, 2, "واحدها", () => new UnitsForm(_unitService));

        page.Controls.Add(UiFactory.CreateHeader("سامانه مدیریت موجودی", "بخش موردنظر را انتخاب کنید"), 0, 0);
        page.Controls.Add(sections, 0, 1);
        Controls.Add(page);
    }

    private void AddSection(TableLayoutPanel sections, int column, string title, Func<Form> createForm)
    {
        var button = UiFactory.CreateButton(title, UiFactory.PrimaryColor);
        button.Dock = DockStyle.Fill;
        button.Font = new Font(Font.FontFamily, 13F, FontStyle.Bold);
        button.Click += (_, _) =>
        {
            using var form = createForm();
            form.ShowDialog(this);
        };
        sections.Controls.Add(button, column, 0);
    }
}

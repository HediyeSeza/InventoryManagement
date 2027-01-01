namespace InventoryManagement.UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            var productService = new InventoryManagement.BLL.Products.ProductService();
            var productLookupService = new InventoryManagement.BLL.Products.ProductLookupService();
            var categoryService = new InventoryManagement.BLL.Categories.CategoryService();
            var unitService = new InventoryManagement.BLL.Units.UnitService();
            Application.Run(new MainForm(productService, productLookupService, categoryService, unitService));
        }
    }
}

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
            Application.Run(new ProductsForm(productService, productLookupService));
        }
    }
}

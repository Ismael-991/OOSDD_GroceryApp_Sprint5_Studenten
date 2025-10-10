using Grocery.App.Views;

namespace Grocery.App
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(GroceryListItemsView), typeof(GroceryListItemsView));
            Routing.RegisterRoute(nameof(ProductView), typeof(ProductView));
            Routing.RegisterRoute(nameof(ChangeColorView), typeof(ChangeColorView));
            Routing.RegisterRoute("Login", typeof(LoginView));
            Routing.RegisterRoute(nameof(BestSellingProductsView), typeof(BestSellingProductsView));
            Routing.RegisterRoute(nameof(BoughtProductsView), typeof(BoughtProductsView));
            // Route voor de tab (optioneel, maar netjes)
            Routing.RegisterRoute(nameof(CategoriesView), typeof(CategoriesView));
            // Route voor navigatie vanaf CategoriesView naar ProductCategoriesView
            Routing.RegisterRoute(nameof(ProductCategoriesView), typeof(ProductCategoriesView));
        }
    }
}

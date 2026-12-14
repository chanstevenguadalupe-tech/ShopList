using ShopList.Maui.Views;

namespace ShopList.Maui
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            //Agrega las rutas de las páginas de la aplicación
            Routing.RegisterRoute(nameof(EdditShopListItemPage), typeof(EdditShopListItemPage));
            Routing.RegisterRoute(nameof(ItemDetailPage), typeof(ItemDetailPage));
        }
    }
}

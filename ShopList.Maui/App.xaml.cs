using Microsoft.Extensions.DependencyInjection;

namespace ShopList.Maui
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            InitializeDb();
        }
        private async void InitializeDb()
        {
            await Data.AppSQLiteDataBase.InitializeDataBaseAsync();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}
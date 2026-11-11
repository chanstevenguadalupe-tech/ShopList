using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Models;
using ShopList.Maui.Views;
using System.Collections.ObjectModel;

namespace ShopList.Maui.ViewModels
{
   public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<ShopListitem> _Items;
        public MainViewModel()
        {
            _Items = new ObservableCollection<ShopListitem>();
            LoadItems();
        }
        private void LoadItems()
        {
            _Items.Add(new ShopListitem { Nombre = "Leche", Cantidad = 2, Comprado = false });
            _Items.Add(new ShopListitem { Nombre = "Pan", Cantidad = 1, Comprado = true });
            _Items.Add(new ShopListitem { Nombre = "Harina", Cantidad = 3, Comprado = false });

        }
        [RelayCommand]
        private async Task ShowNewItemFormAsync()
        {
            await Shell.Current.GoToAsync(nameof(EdditShopListItemPage));
        }
    }
}

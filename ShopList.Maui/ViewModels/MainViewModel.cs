using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Data;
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
            LoadItems();
        }
        private async Task LoadItems()
        {
            //{
            //    _Items.Add(new ShopListitem { Nombre = "Leche", Cantidad = 2, Comprado = false });
            //    _Items.Add(new ShopListitem { Nombre = "Pan", Cantidad = 1, Comprado = true });
            //    _Items.Add(new ShopListitem { Nombre = "Harina", Cantidad = 3, Comprado = false });

            //}
            var allItems = await AppSQLiteDataBase.GetAllAsync();
            Items = new ObservableCollection<ShopListitem>(allItems);

        }
        [RelayCommand]
        private async Task ShowItemDetailsAsync(ShopListitem item)
        {
            await Shell.Current.GoToAsync(nameof(ItemDetailPage), new Dictionary<string, object>
            {
                { "Item", item}
            });

        }
        [RelayCommand]
        private async Task ShowNewItemFormAsync()
        {
            await Shell.Current.GoToAsync(nameof(EdditShopListItemPage),
                new Dictionary<string, object>
                {
                    { "Item", new ShopListitem() },
                    {"ParentRefreshAction", RefreshAddedAsync }
                });
        }

        public async Task RefreshAddedAsync(ShopListitem addedItem)
        {
            if (addedItem != null)
            {
                Items.Add(addedItem);
            }
        }
        
           
        }
    }


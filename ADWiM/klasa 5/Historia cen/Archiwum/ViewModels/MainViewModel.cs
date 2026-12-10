using Archiwum.Models;
using Archiwum.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Archiwum.ViewModels
{
    public partial class MainViewModel:ObservableObject
    {
        [ObservableProperty]
        public string searchText="";
        public PricesProvider pp { set{
                Products = new ObservableCollection<Product>(value.Products);
                FilteredProducts = new ObservableCollection<Product>(value.Products);
            } }
        public ObservableCollection<Product> Products { get; set; } = new ObservableCollection<Product>();
        public ObservableCollection<Product> FilteredProducts { get; set; } = new ObservableCollection<Product>();
        [ObservableProperty]
        public Product? selectedProduct;

        partial void OnSearchTextChanged(string? oldValue, string newValue)
        {
            Filter(newValue);
        }
        public void Filter(string text)
        {
            FilteredProducts.Clear();
            if(searchText=="")
            {
                foreach(var p in Products)
                {
                    FilteredProducts.Add(p);
                }
                return;
            }
            
            foreach(var p in Products)
            {
                if (p.Name.Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase))
                FilteredProducts.Add(p);
            }
        }
        [RelayCommand]
        public async Task OpenProductPage()
        {
            var parameters = new ShellNavigationQueryParameters
            {
                { "Product", SelectedProduct }
            };
            SelectedProduct = null;
            await Shell.Current.GoToAsync(
                nameof(ProductPage),
                parameters
            );
        }
    }
}

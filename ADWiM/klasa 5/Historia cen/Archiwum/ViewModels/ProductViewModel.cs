using Archiwum.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Archiwum.ViewModels
{
    public partial class ProductViewModel:ObservableObject,IQueryAttributable
    {
        [ObservableProperty]
        public string name;
        private Product product;

        [ObservableProperty]
        public ObservableCollection<YearGroup> prices = new();
        public class YearGroup : List<ProductPrice>
        {
            public int Year { get; set; }
            public YearGroup(int year, List<ProductPrice> prices):base(prices)
            {
                Year = year;
            }
        }


        public void ApplyQueryAttributes(
           IDictionary<string, object> query)
        {
            if (query.TryGetValue("Product", out var value)
                && value is Product receivedProduct)
            {
                product = receivedProduct;
                Name = product.Name;
                Prices = new ObservableCollection<YearGroup>(
                    product.Prices.OrderBy(p=>p.Date).GroupBy(p => p.Year).Select(x => new YearGroup(x.Key, new List<ProductPrice>(x)))
                    );
                int x = 0;
            }
        }
    }
}

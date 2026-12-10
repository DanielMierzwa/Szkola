using Archiwum.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Archiwum.ViewModels
{
    public partial class StatisticsViewModel : ObservableObject
    {
        public PricesProvider pp
        {
            set
            {
                GenerateStatistics(value);
            }
        }
        [ObservableProperty]
        string theMostExpensiveProductName;
        [ObservableProperty]
        float theMostExpensiveProductPrice;

        [ObservableProperty]
        string theCheapestProductName;
        [ObservableProperty]
        float theCheapestProductPrice;

        [ObservableProperty]
        string theBiggestPriceRiseProductName;
        [ObservableProperty]
        float theBiggestPriceRisePercent;

        [ObservableProperty]
        string theBiggestPriceFallProductName;
        [ObservableProperty]
        float theBiggestPriceFallPercent;

        public void GenerateStatistics(PricesProvider PP)
        {
            Product searchedProduct = PP.Products.OrderBy(p => p.Latest.Price).Last();
            theMostExpensiveProductName = searchedProduct.Name;
            theMostExpensiveProductPrice = searchedProduct.Latest.Price;

            searchedProduct = PP.Products.OrderBy(p => p.Latest.Price).First();
            TheCheapestProductName = searchedProduct.Name;
            theCheapestProductPrice = searchedProduct.Latest.Price;

            searchedProduct = PP.Products.OrderBy(p => p.GetPercentRiseofPrice()).Last();
            theBiggestPriceRiseProductName = searchedProduct.Name;
            theBiggestPriceRisePercent = searchedProduct.GetPercentRiseofPrice();

            searchedProduct = PP.Products.OrderBy(p => p.GetPercentRiseofPrice()).First();
            theBiggestPriceFallProductName = searchedProduct.Name;
            theBiggestPriceFallPercent = searchedProduct.GetPercentRiseofPrice();
            int x = 0;
        }
    }
}

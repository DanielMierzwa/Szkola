
using System;
using System.Collections.Generic;
using System.Text;

namespace Archiwum.Models
{
    public class PricesProvider
    {
        public List<Product> Products { get; set; } = new();

        //static PricesProvider instance = null;
        //public static PricesProvider GetInstance()
        //{
        //    if (instance == null)
        //        instance = new PricesProvider();
        //    return instance;
        //}
        public PricesProvider()
        {

            InitializeAsync().Wait();
        }

        public async Task InitializeAsync()
        {
            // Propozycja - w jaki sposób można wczytać dane z wszystkich plików
            var productsDict = new Dictionary<string, Product>();
            var files = await LoadFilesAsync(2006, 2019);
            foreach (var e in files)
            {
                foreach (var line in e.Skip(1))
                {
                    var colums = line.Replace("\"", "").Split(";");
                    if (colums.Count() < 7)
                        continue;
                    var date = new DateTime(int.Parse(colums[5]), ConvertMonthToIndex(colums[2]),1);
                    var price = new ProductPrice() { Date = date, Price = float.Parse(colums[6]) };
                    string name = colums[3];
                    if (productsDict.ContainsKey(name))
                    {
                        productsDict[name].Prices.Add(price);
                    }
                    else
                    {
                        var product = new Product() { Name = name };
                        product.Prices.Add(price);
                        productsDict.Add(name, product);
                    }
                }
            }

            foreach(var p in productsDict)
            {
                Products.Add(p.Value);
            }

   }

        private async Task<List<string[]>> LoadFilesAsync(int startYear, int endYear)
        {
            var result = new List<string[]>();
            for(int year=startYear;year<=endYear;year++)
            {
                result.Add(await LoadFileAsync(year));
            }

            return result;
        }

        private async Task<string[]> LoadFileAsync(int year)
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync($"{year}.csv");
            using var reader = new StreamReader(stream);
            var contents = reader.ReadToEnd();
            return contents.Split("\n"); // Zwracanie wyniku jako tablica z wierszami, \n to znak nowej linii (Linux)
        }

        private int ConvertMonthToIndex(string month)
        {
            switch(month)
            {
                case "styczeń":     return 1;
                case "luty":        return 2;
                case "marzec":      return 3;
                case "kwiecień":    return 4;
                case "maj":         return 5;
                case "czerwiec":    return 6;
                case "lipiec":      return 7;
                case "sierpień":    return 8;
                case "wrzesień":    return 9;
                case "październik": return 10;
                case "listpad":     return 11;
                case "grudzień":    return 12;
                default: return 1;
            }
        }

        // Jeżeli macie taką potrzebę, tutaj możecie dodać metody pomocnicze - na wzór Repository Pattern
    }
}

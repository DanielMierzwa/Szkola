using System;
using System.Collections.Generic;
using System.Text;

namespace Archiwum.Models
{
    public class Product
    {
        public List<ProductPrice> Prices { get; set; } = new List<ProductPrice>();
        public string Name { get; set; }

        public ProductPrice? Latest => Prices.OrderBy(p => p.Date).LastOrDefault();
        public int GetPercentRiseofPrice()
        {
            float x =  Prices.OrderBy(p => p.Date).First().Price/Latest.Price;
            if (x > 1)
                return (int)((x - 1) * 10);
            return (int)(-(1-x) * 10);
        }

        public int RecordCount => Prices.Count();
    }
}

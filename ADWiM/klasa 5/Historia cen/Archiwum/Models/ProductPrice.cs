using System;
using System.Collections.Generic;
using System.Text;

namespace Archiwum.Models
{
    public class ProductPrice
    {
        private DateTime date;
        public DateTime Date { get=>date; set { Year = value.Year; date = value; } }
        public int Year { get; set; }
        public float Price { get; set; }
    }
}

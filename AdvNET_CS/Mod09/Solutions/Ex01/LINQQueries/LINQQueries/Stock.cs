using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LINQQueries
{
    class Stock
    {
        public string Ticker {get; set;}
        public string Name { get; set; }
        public double Price { get; set; }

        public Stock(string ticker, string name, double price)
        {
            this.Ticker = ticker;
            this.Name = name;
            this.Price = price;
        }
    }
}

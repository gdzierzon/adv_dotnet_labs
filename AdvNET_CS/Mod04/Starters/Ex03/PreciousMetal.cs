using System;
using System.Text;
using System.Collections;

namespace CommoditiesMarket
{
    public class PreciousMetal
    {
        public PreciousMetal(string name, double quantity, double price)
        {
            Name = name;
            Quantity = quantity;
            Price = price;
        }

        public string Name { get; set; }
        public double Quantity { get; set; }
        public double Price { get; set; }

        public double Value
        {
            get { return Price * Quantity; }
        }

        public override string ToString()
        {
            return string.Format("{0,-30} value {1:C}", Name, Value);
        }
    }
}

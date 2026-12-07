using System;
using System.Collections.Generic;
using System.Text;

namespace PortfolioManager
{
    public class Stock : Investment
    {
        public Stock(string invName, string ownerName, double quote, double qty)
            : base(invName, ownerName, quote, qty)
        {
        }

        public override double GetValue()
        {
            return Price * Quantity;
        }
    }
}

using System;

namespace PortfolioManager
{
    public abstract class Investment
    {
        public string InvestmentName { get; set; }
        public string OwnerName { get; set; }
        public double Price { get; set; }
        public double Quantity { get; set; }

        public Investment(string invName, string ownerName, double quote, double qty)
        {
            InvestmentName = invName;
            OwnerName = ownerName;
            Price = quote;
            Quantity = qty;
        }

        public abstract double GetValue();
    }
}

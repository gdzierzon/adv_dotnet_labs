using System;

namespace PortfolioManager
{
    public class Bond : Investment
    {
        public double Time { get; set; }
        public double InterestRate { get; set; }

        public Bond(string invName, string ownerName, double quote, double qty, double rate)
            : this(invName, ownerName, quote, qty, rate, 1.0)
        {
        }

        public Bond(string invName, string ownerName, double quote, double qty, double rate, double term)
            : base(invName, ownerName, quote, qty)
        {
            Time = term;
            InterestRate = rate;
        }

        public override double GetValue()
        {
            return Price * Quantity * (1.0 + InterestRate * Time);
        }
    }
}

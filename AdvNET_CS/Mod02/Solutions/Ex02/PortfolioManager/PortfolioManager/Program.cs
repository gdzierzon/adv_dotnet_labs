using System;

namespace PortfolioManager
{
    class Program
    {
        static void Main(string[] args)
        {
            Investment[] Inv = new Investment[5];
            Inv[0] = new Stock("IBM", "Natalie", 88.0, 100.0);
            Inv[1] = new Bond("FederalBond", "Zack", 1000, 100.0, 0.06);
            Inv[2] = new Stock("MSFT", "Brittany", 25.43, 50.0);
            Inv[3] = new Bond("USAA", "Mary", 13.34, 25.0, 0.12);
            Inv[4] = new Stock("SONY", "Mark", 32.4, 40.0);

            foreach (Investment OneInv in Inv)
            {
                Console.WriteLine("{0}'s {1} is valued at {2:c}",
                        OneInv.OwnerName, OneInv.InvestmentName, OneInv.GetValue());
            }
        }
    }
}

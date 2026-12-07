using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace CommoditiesMarket
{
    class Program
    {
        static void Main(string[] args)
        {
            PreciousMetals currentPortfolio = new PreciousMetals("Dr. Bob");
            currentPortfolio.Add(new PreciousMetal("Gold", 400.0, 21.0));
            currentPortfolio.Add(new PreciousMetal("Silver", 10.0, 120.0));
			currentPortfolio.Add(new PreciousMetal("Platinum", 600.0, 10.0));
			currentPortfolio.Add(new PreciousMetal("Electra", 200.0, 100.0));
			currentPortfolio.Add(new PreciousMetal("Plutonium", 600000.0, 0.1));
			currentPortfolio.Add(new PreciousMetal("Radium", 500000.0, 10.0));

            // List current portfolio
            Console.WriteLine("List of portfolio using foreach loop");
            Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
            foreach (PreciousMetal pm in currentPortfolio)
                Console.WriteLine(pm.Name);
            Console.WriteLine();
            // Optional step:
            Console.WriteLine("List of portfolio using explicit Enumerator");
            Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
            IEnumerator<PreciousMetal> ie = currentPortfolio.GetEnumerator();
            while (ie.MoveNext())
            {
                PreciousMetal curMetal = (PreciousMetal)ie.Current;
                Console.WriteLine(curMetal.Name);
            }

        }
    }
}

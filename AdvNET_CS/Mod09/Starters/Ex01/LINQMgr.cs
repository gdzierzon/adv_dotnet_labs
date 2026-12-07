using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;

namespace LINQQueries
{
    class LINQMgr
    {
        static void Main(string[] args)
        {
            List<Stock> stockList = new List<Stock>();
            stockList.Add(new Stock("SIX", "Six Flags", 1.15));
            stockList.Add(new Stock("IBM", "Intl Business Machines", 128.53));
            stockList.Add(new Stock("BRK-A", "Berkshire Hathaway Inc", 113000.00));
            stockList.Add(new Stock("MSFT", "Microsoft Corp", 26.16));
            stockList.Add(new Stock("HOME", "Home Depot", 10.25));
            stockList.Add(new Stock("XOM", "Exxon Mobil Corp", 81.70));

            Console.WriteLine("Company Names -->");
            
            // TODO: List the company name of each stock
           



            Console.WriteLine();
            Console.WriteLine("Stocks costing over $25.00 -->");

            // TODO: List the company name of each stock whose
            //       price is at least $25.00





            Console.WriteLine();
            Console.WriteLine("Tickers and names -->");

            // TODO: List the ticker and company name of each stock





            Console.WriteLine();
            Console.WriteLine("Min and Max Prices for stocks -->");

            // TODO: List the min and max stock prices





        }
    }
}

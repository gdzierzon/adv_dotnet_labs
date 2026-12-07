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

            // List the company name of each stock
            var nameList = from s in stockList
                           select s.Name;

            Console.WriteLine("Company Names -->");
            foreach (string name in nameList)
            {
                Console.WriteLine(name);
            }
            Console.WriteLine();

            // List the company name of each stock whose
            // price is at least $25.00
            var expensiveList = from s in stockList
                                where s.Price >= 25
                                select s.Name;

            Console.WriteLine("Stocks costing over $25.00 -->");
            foreach (string name in expensiveList)
            {
                Console.WriteLine(name);
            }
            Console.WriteLine();

            // List the ticker and company name of each stock
            var miscList = from s in stockList
                                select new
                                {
                                    Ticker = s.Ticker,
                                    Name = s.Name.ToUpper()
                                };

            Console.WriteLine("Tickers and names -->");
            foreach (var info in miscList)
            {
                Console.WriteLine("Ticker: {0,-6}  Name: {1}", info.Ticker, info.Name);
            }
            Console.WriteLine();

            // List the min and max stock prices
            var priceList = from s in stockList
                           select s.Price;

            Console.WriteLine("Min and Max Prices for stocks -->");
            Console.WriteLine("Min Price: {0:C}  Max Price: {1:C}", priceList.Min(), priceList.Max());
        }
    }
}

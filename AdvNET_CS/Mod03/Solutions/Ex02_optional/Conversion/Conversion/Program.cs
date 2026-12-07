using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using System.IO;

namespace Conversion
{
    class Program
    {
        static void Main(string[] args)
        {
            // Get culture / formats of input file
            CultureInfo ciES = new CultureInfo("es-ES");
            NumberFormatInfo numFmtES = ciES.NumberFormat;
            DateTimeFormatInfo dateFmtES = ciES.DateTimeFormat;

            // Get culture / formats of output file
            CultureInfo ciRU = new CultureInfo("ru-RU");
            NumberFormatInfo numFmtRU = ciRU.NumberFormat;
            DateTimeFormatInfo dateFmtRU = ciRU.DateTimeFormat;

            StreamReader sr = new StreamReader(@"c:\ADVNET_CS\DataFiles\OrderData.txt");
            StreamWriter sw = new StreamWriter("Audit.txt");

            Console.WriteLine("{0,-5}  {1,-20}  {2,10}   {3,-20}",
                "Order", "Customer", "Amount", "Shipped");
            Console.WriteLine("{0,-5}  {1,-20}  {2,10}   {3,-20}",
                "-----", "--------", "------", "-------");

            while (!sr.EndOfStream)
            {
                string buffer = sr.ReadLine()!;

                // Parse the data out of the line
                string[] tokens = buffer.Split('|');
                int orderNum = Convert.ToInt32(tokens[0]);
                string name = tokens[1];
                double amount = Double.Parse(tokens[2], numFmtES);
                DateTime shipDate = DateTime.Parse(tokens[3], dateFmtES);

                // Convert the amount to USD (1 euro -> 1.6 USD)
                double dollarAmount = amount * 1.6;

                // Display results
                Console.WriteLine("{0,-5}  {1,-20}  {2,10:C}   {3,-20:MMM d, yyyy}",
                    orderNum, name, dollarAmount, shipDate);

                // Generate record in audit file
                string buf = string.Format("{0},{1},{2},{3}",
                    orderNum, name, amount.ToString("F2", numFmtRU),
                    shipDate.ToString("d MMMM yyyy", dateFmtRU));
                sw.WriteLine(buf);
            }
            sr.Close();
            sw.Close();
        }
    }
}

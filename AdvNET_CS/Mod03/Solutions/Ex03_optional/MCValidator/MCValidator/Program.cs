using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;

namespace MCValidator
{
    class Program
    {
        static void Main(string[] args)
        {
            Regex regMasterCard = new Regex(@"^(\d{4}[-])(\d{4}[-])(\d{4}[-])(\d{4})$");
            Regex regAMEX = new Regex(@"^(\d{3}[-])(\d{6}[-])(\d{5})$");
            StreamReader sr = new StreamReader(@"c:\ADVNET_CS\DataFiles\MasterCardData.txt");

            // Display results
            Console.WriteLine("{0,-20}  {1,-25}", "Card Number", "Message");
            Console.WriteLine("{0,-20}  {1,-25}", "-----------", "-------");

            string message = "";
            while (!sr.EndOfStream)
            {
                string buffer = sr.ReadLine()!;

                if (regMasterCard.IsMatch(buffer))
                    message = "Possible MasterCard number";
                else
                {
                    message = "Invalid";
                    if (regAMEX.IsMatch(buffer))
                    {
                        message = "Possible AMEX number";
                    }
                }    

                // Display results
                Console.WriteLine("{0,-20}  {1,-25}", buffer, message);
            }
            sr.Close();
        }
    }

}

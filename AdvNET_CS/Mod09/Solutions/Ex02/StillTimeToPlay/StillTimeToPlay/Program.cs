using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TimeToPlay
{
    class Program
    {
        static void Main(string[] args)
        {

            //*************************************************************************************
            //Option 1
            //*************************************************************************************
            int[] numbers = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var query1 = from n in numbers
                        select digits[n];

            foreach (var num in query1)
            {
                Console.WriteLine(num);
            }

            Console.WriteLine();

            //*************************************************************************************
            //Option 2
            //*************************************************************************************
            string[] setA = { "Ezra", "Ian", "Cameron" };
            string[] setB = { "Natalie", "Brittany", "Zachary" };
            var query2 = from a in setA
                        from b in setB
                        where a.CompareTo(b) < 0
                        select new { a, b };

            foreach (var name in query2)
            {
                Console.WriteLine(name);
            }

            Console.WriteLine();

            //*************************************************************************************
            //Option 3
            //*************************************************************************************
            string[] names = { "Jennifer", "Jason", "Kristin", "Sue", "Martin" };
            var oneElement = names.First((n) => n.Length < 6);

            foreach (var name in oneElement)
            {
                Console.WriteLine(name);
            }

            Console.WriteLine();

            //*************************************************************************************
            //Option 4
            //*************************************************************************************
            string[] setC = { "Dallas", "Chicago", "Boston" };
            string[] setD = { "Boston", "Chicago", "Dallas" };
            var match = setC.SequenceEqual(setB);
            Console.WriteLine(match);

            Console.WriteLine();

            //*************************************************************************************
            //Option 5
            //*************************************************************************************
            string[] cities = { "Boston", "Baltimore", "Orlando", "Atlanta", "Dallas", "Phoenix", "San Diego" };
            var query5 = cities.Take(3);
            foreach (var city in query5)
            {
                Console.WriteLine(city);
            }

            Console.WriteLine();

            //*************************************************************************************
            //Option 6
            //*************************************************************************************
            var query6 = from n in Enumerable.Range(1, 10)
                         select new
                         {
                            Value = n,
                            Result = (n % 2 == 0 ? "even" : "odd")
                         };
            foreach (var num in query6)
            {
                Console.WriteLine(num);
            }
            
        }
    }
}


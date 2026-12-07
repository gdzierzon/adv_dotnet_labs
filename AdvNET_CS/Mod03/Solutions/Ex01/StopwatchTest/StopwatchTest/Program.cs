using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace StopwatchTest
{
    static class Program
    {
        static void Main()
        {
            int numReps;
            Console.WriteLine("Enter number of repetitions: ");
            numReps = Convert.ToInt32(Console.ReadLine());

            Stopwatch watch = new Stopwatch();

            string s = "";
            watch.Start();
            for (int i = 0; i < numReps; i++)
                s += "x";
            watch.Stop();
            Console.WriteLine(
                "Elapsed time for building string: {0} milliseconds", watch.ElapsedMilliseconds);

            watch.Reset();

            StringBuilder sb = new StringBuilder();
            watch.Start();
            for (int i = 0; i < numReps; i++)
                sb.Append("x");
            watch.Stop();
            Console.WriteLine(
                "Elapsed time for building string using StringBuilder: {0} milliseconds", watch.ElapsedMilliseconds);
        }
    }
}
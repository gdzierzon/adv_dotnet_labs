using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;

namespace PLINQPlay
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rng = new Random();
            List<int> numList = (from n in Enumerable.Range(1, 100000)
                          select rng.Next(1, 100000)).ToList();
 
            Stopwatch watch = new Stopwatch();
            watch.Start();
            var matching = from n in numList
                           where n % 2113 == 0
                           orderby n
                           select n;
            foreach (int num in matching) 
                //Console.WriteLine(num);
            watch.Stop();
            Console.WriteLine("Sequential: {0} ms", watch.ElapsedMilliseconds);

            watch.Reset();
            watch.Start();
            var parallelMatching = from n in numList.AsParallel()
                           where n % 2113 == 0
                           orderby n
                           select n;
            foreach (int num in parallelMatching) 
                //Console.WriteLine(num);
            watch.Stop();
            Console.WriteLine("Parallel: {0} ms", watch.ElapsedMilliseconds);

        }
    }
}

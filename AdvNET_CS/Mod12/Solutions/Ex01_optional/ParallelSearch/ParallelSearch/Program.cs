using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;

namespace ParallelSearch
{
    class Program
    {
        static List<string> words = new List<string>();
        static int totalZs = 0;

        static void CountingZZZs(int index)
        {
            if (words[index].Contains('Z'))
                Interlocked.Add(ref totalZs, 1);
        }

        // OPTIONAL STEP
        static void CountingZZZs(string word)
        {
            if (word.Contains('Z'))
                Interlocked.Add(ref totalZs, 1);
        }

        static void Main(string[] args)
        {
            StreamReader sr = new StreamReader(@"c:\AdvNET_CS\DataFiles\5000Words.txt");
            while (!sr.EndOfStream)
            {
                words.Add(sr.ReadLine()!);
            }
            sr.Close();

            Parallel.For(0, words.Count() - 1, CountingZZZs);

            Console.WriteLine("{0} words contain a Z", totalZs);

            // OPTIONAL STEP

            totalZs = 0;

            Parallel.ForEach(words, CountingZZZs);

            Console.WriteLine("{0} words contain a Z", totalZs);
        }
    }
}

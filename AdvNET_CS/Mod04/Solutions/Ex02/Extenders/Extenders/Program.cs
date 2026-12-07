using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Extenders
{
    class Program
    {
        static void Main(string[] args)
        {
            int evenNum = 12;
            int oddNum = 13;
            Console.WriteLine("{0} - Even? {1}", evenNum, evenNum.IsEven());
            Console.WriteLine("{0} - Even? {1}", oddNum, oddNum.IsEven());
            Console.WriteLine("{0} - Odd? {1}", evenNum, evenNum.IsOdd());
            Console.WriteLine("{0} - Odd? {1}", oddNum, oddNum.IsOdd());

            Console.WriteLine();

            int num = 20;
            int[] list = { 5, 10, 15, 20, 25, 30 };
            Console.WriteLine("{0} - Is in list? {1}", num, num.IsInList(list));
            num = 22;
            Console.WriteLine("{0} - Is in list? {1}", num, num.IsInList(list));

            Console.WriteLine();

            String phrase = "Apples and Bananas";
            Console.WriteLine("{0} - Left 4? {1}", phrase, phrase.Left(4));
            Console.WriteLine("{0} - Left 44? {1}", phrase, phrase.Left(44));
            Console.WriteLine("{0} - Right 4? {1}", phrase, phrase.Right(4));
            Console.WriteLine("{0} - Right 44? {1}", phrase, phrase.Right(44));

        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace DisplayInts
{
    delegate void DisplayInvoker(int[] nums);

    class Program
    {
        static void DisplayOnIndividualLines(int[] nums)
        {
            for (int i = 0; i < nums.Length; i++)
            {
                Console.WriteLine(nums[i].ToString());
            }
        }

        static void DisplayOnOneLine(int[] nums)
        {
            for (int i = 0; i < nums.Length; i++)
            {
               Console.Write( String.Format("{0} ", nums[i].ToString()));
            }
            Console.WriteLine();
        }


        static void Main(string[] args)
        {
            int[] list = { 50, 53, 45, 24, 22, 18, 53, 89, 60 };

            // define the delegate variable
            DisplayInvoker display;

            // set the delegate to reference DisplayOnIndividualLines
            display = new DisplayInvoker(DisplayOnIndividualLines);
            Console.WriteLine("Test 1:");
            display(list);

            // set the delegate to reference DisplayOnOneLine
            display = new DisplayInvoker(DisplayOnOneLine);
            Console.WriteLine("Test 2:");
            display(list);
            Console.WriteLine();

            // make the delegate reference both display functions
            display += new DisplayInvoker(DisplayOnIndividualLines);
            Console.WriteLine("Test 3:");
            display(list);
        }
    }
}

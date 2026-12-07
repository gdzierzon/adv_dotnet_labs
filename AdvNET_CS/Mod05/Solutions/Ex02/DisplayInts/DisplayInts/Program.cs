using System;
using System.Threading;
using System.Threading.Tasks;

class PrintInts
{
    delegate void DisplayInvoker(int[] nums);
    delegate int SumInvoker(int[] args);

    class Program
    {
        static void DisplayOnIndividualLines(int[] nums)
        {
            for (int i = 0; i < nums.Length; i++)
            {
                Console.WriteLine(nums[i].ToString());
            }
            Console.WriteLine();
        }

        static void DisplayOnOneLine(int[] nums)
        {
            for (int i = 0; i < nums.Length; i++)
            {
                Console.Write(String.Format("{0} ", nums[i].ToString()));
            }
            Console.WriteLine();
        }

        public static int SumTheNumbers(int[] args)
        {
            int i;
            int sum = 0;
            for (i = 0; i <= args.GetUpperBound(0); i++)
            {

                sum += args[i];
            }
            Thread.Sleep(5000);
            return sum;
        }

        // .NET Framework version: AddingIsDone(IAsyncResult ar) + EndInvoke.
        // .NET 10 version: the callback receives the completed Task<int>,
        // and Result plays the role of EndInvoke.
        public static void AddingIsDone(Task<int> completed)
        {
            int sum = completed.Result;
            Console.WriteLine("The sum is {0}", sum);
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

            // testing asynchronous invocation
            // Delegate.BeginInvoke/EndInvoke throw PlatformNotSupportedException
            // on .NET (Core / 5+). Run the delegate on a thread-pool thread with
            // Task.Run, and register AddingIsDone as the completion callback.
            SumInvoker asyncMath = new SumInvoker(SumTheNumbers);
            Task<int> sumTask = Task.Run(() => asyncMath(list));
            sumTask.ContinueWith(AddingIsDone);

            Console.WriteLine("Wait 5 seconds for answer and then press enter to end this program...");
            Console.ReadLine();

        }
    }
}

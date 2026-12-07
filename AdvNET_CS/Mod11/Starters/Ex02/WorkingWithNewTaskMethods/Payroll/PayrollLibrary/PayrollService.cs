using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PayrollLibrary
{
    public static class PayrollService
    {
        static ConcurrentBag<int> listOfThreadIDs = new ConcurrentBag<int>();
        static Random rand;
        static string lockvar = "";
        static Stopwatch watch = new Stopwatch();

        static PayrollService()
        {
            rand = new Random(1);  //seed value is hard coded to produce the same sequence of random numbers
            //for repeatable comparisons of processing order and techniques
            //for example, compare using Tasks with ordinary Thread
        }

        public static int CollectEmployeeHoursAndBilling()
        {
            DisplayCallingMethod("start");
            waitRandom();
            DisplayCallingMethod("end");
            return rand.Next(25, 226);
        }

        public static void CalculateEmployeePayroll()
        {
            DisplayCallingMethod("start");
            waitRandom();
            DisplayCallingMethod("end");
        }

        public static void PrepareUpdateToGovernmentTaxingAuthorities()
        {
            DisplayCallingMethod("start");
            waitRandom();
            DisplayCallingMethod("end");
        }

        public static void UpdateEmployeeDataToFederalTaxAuthorities()
        {
            DisplayCallingMethod("start");
            waitRandom();
            DisplayCallingMethod("end");
        }

        public static void UpdateEmployeeDataToStateIncomeTaxAuthorities()
        {
            DisplayCallingMethod("start");
            waitRandom();
            DisplayCallingMethod("end");
        }

        public static void UpdateCorporateDataToFederalTaxAuthorities()
        {
            DisplayCallingMethod("start");
            waitRandom();
            DisplayCallingMethod("end");
        }

        public static void UpdateCorporateDataToStateTaxAuthorities()
        {
            DisplayCallingMethod("start");
            waitRandom();
            DisplayCallingMethod("end");
        }

        public static void PrepareAndPrintEmployeeChecks()
        {
            DisplayCallingMethod("start");
            waitRandom();
            DisplayCallingMethod("end");
        }

        public static void PrintEmployeePayrollReports()
        {
            DisplayCallingMethod("start");
            waitRandom();
            DisplayCallingMethod("end");
        }

        public static void PrintMiscCorporatePayrollReports()
        {
            DisplayCallingMethod("start");
            waitRandom();
            DisplayCallingMethod("end");
        }

        public static void ArchiveResults()
        {
            DisplayCallingMethod("start");
            waitRandom();
            DisplayCallingMethod("end");
        }

        public static void PrepareSystemForNextPayrollCycle()
        {
            DisplayCallingMethod("start");
            waitRandom();
            DisplayCallingMethod("end");
        }

        public static void DisplayCallingMethod(string message)
        {
            //when 1 method calls another, a call stack is created
            //  GetFrames [0] on the stack is always this method 'DisplayCallingMethod' 
            //  GetFrames [1] is the method that invoked this method
            //  in an exe type app, Main starts everything and will be the highest numbered frame index
            //  if 1 is the highest frameindex, this method 'always 0' must have been called by Main

            lock (lockvar)   //only allow 1 thread inside at a time
            {
                int threadId = GetAndRecordThreadId();
                Console.WriteLine("- - - - ");
                var stack = new StackTrace();

                string methodName = stack.FrameCount > 1 ? stack.GetFrames()[1].GetMethod()!.Name : "Main";
                Console.WriteLine("T[{0}]  [{1}] {2,-50} {3}", threadId.ToString("0000"), message.PadRight(7), methodName, watch.ElapsedMilliseconds);
            }
        }

        public static int GetDistinctNumberOfThreadsUsed()
        {
            return listOfThreadIDs.Distinct().Count();
        }

        public static void BeginCountDown()
        {
            watch.Reset();
            watch.Start();
        }

        public static void EndCountDown()
        {
            watch.Stop();
        }

        static void waitRandom()
        {
            Thread.Sleep(rand.Next(100, 2800));
        }

        public static int GetAndRecordThreadId()
        {
            int threadId = Thread.CurrentThread.GetHashCode();
            listOfThreadIDs.Add(threadId);
            return threadId;
        }
    }
}

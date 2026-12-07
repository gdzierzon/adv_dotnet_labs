using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using PayrollLibrary;

namespace PayrollProcessingApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            PayrollService.BeginCountDown();   //starts a timer
            Console.WriteLine("Thread   [descr  ] Method Name                                     Time Elapsed");
            PayrollService.DisplayCallingMethod("starting");  //displays the name of this (Main) method + a message

            //A Sequence of operations related to Payroll

            //Collect inputs
            //   not essential, but TaskCreationOptions.LongRunning indicates the thread shouldn't be created from the ThreadPool
            //   thread pool is for short running threads where the overhead of creating and destroying is offset by pulling from pool
            Task t1 = Task.Factory.StartNew(() => PayrollService.CollectEmployeeHoursAndBilling(), TaskCreationOptions.LongRunning);
            Task t2 = t1.ContinueWith((t) => PayrollService.CalculateEmployeePayroll(), TaskContinuationOptions.LongRunning);

            //Send data to government agencies
            Task t3 = t2.ContinueWith((t) => PayrollService.PrepareUpdateToGovernmentTaxingAuthorities());
            t3.Wait();

            Task t4 = Task.Factory.StartNew(() => PayrollService.UpdateEmployeeDataToFederalTaxAuthorities());
            Task t5 = Task.Factory.StartNew(() => PayrollService.UpdateEmployeeDataToStateIncomeTaxAuthorities());
            Task milestone = Task.WhenAny(t4, t5).ContinueWith((t) => Console.WriteLine("First of Employee Data complete"));
            Task.WhenAll(t4, t5).Wait();

            Task t6 = Task.Factory.StartNew(() => PayrollService.UpdateCorporateDataToFederalTaxAuthorities());
            Task t7 = Task.Factory.StartNew(() => PayrollService.UpdateCorporateDataToStateTaxAuthorities());
            milestone = Task.WhenAny(t6, t7).ContinueWith((t) => Console.WriteLine("First of Corporation data complete"));
            Task.WhenAll(t6, t7).Wait();

            //Print reports and checks
            Task t8 = Task.Factory.StartNew(() => PayrollService.PrepareAndPrintEmployeeChecks());
            Task t9 = Task.Factory.StartNew(() => PayrollService.PrintEmployeePayrollReports());
            Task t10 = Task.Factory.StartNew(() => PayrollService.PrintMiscCorporatePayrollReports());
            milestone = Task.WhenAny(t8, t9, t10).ContinueWith((t) => Console.WriteLine("First Print Job Complete"));
            Task.WhenAll(t8, t9, t10).Wait();

            //Finish and prepare for next cycle
            Task.Factory.StartNew(() => PayrollService.ArchiveResults()).ContinueWith(
                 (t) => PayrollService.PrepareSystemForNextPayrollCycle()).Wait();

            PayrollService.DisplayCallingMethod("end");  //displays the name of this (Main) method + a message
            PayrollService.EndCountDown();    //timer is turned off

            Console.WriteLine("\r\n\r\n{0} distinct threads were used inside Payroll Service", PayrollService.GetDistinctNumberOfThreadsUsed());
            Console.WriteLine("Press enter to quit");

            Console.ReadLine();
        }
    }
}

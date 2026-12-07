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
            PayrollService.CollectEmployeeHoursAndBilling();
            PayrollService.CalculateEmployeePayroll();

            //Send data to government agencies
            PayrollService.PrepareUpdateToGovernmentTaxingAuthorities();
            PayrollService.UpdateEmployeeDataToFederalTaxAuthorities();
            PayrollService.UpdateEmployeeDataToStateIncomeTaxAuthorities();
            PayrollService.UpdateCorporateDataToFederalTaxAuthorities();
            PayrollService.UpdateCorporateDataToStateTaxAuthorities();

            //Print reports and checks
            PayrollService.PrepareAndPrintEmployeeChecks();
            PayrollService.PrintEmployeePayrollReports();
            PayrollService.PrintMiscCorporatePayrollReports();

            //Finish and prepare for next cycle
            PayrollService.ArchiveResults();
            PayrollService.PrepareSystemForNextPayrollCycle();

            PayrollService.DisplayCallingMethod("end");  //displays the name of this (Main) method + a message
            PayrollService.EndCountDown();    //timer is turned off

            Console.WriteLine("\r\n\r\n{0} distinct threads were used inside Payroll Service", PayrollService.GetDistinctNumberOfThreadsUsed());
            Console.WriteLine("Press enter to quit");

            Console.ReadLine();
        }
    }
}

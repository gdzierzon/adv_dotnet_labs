using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Extenders
{
    static class MyExtenders
    {

        public static bool IsEven(this int num)
        {
            return num % 2 == 0;
        }


        public static bool IsOdd(this int num)
        {
            return num % 2 != 0;
        }


        public static bool IsInList(this int num, int[] list)
        {
            foreach (int item in list)
            {
                if (item == num)
                {
                    return true;
                }
            }
            return false;
        }


        public static string Left(this string str, int numChars)
        {
            if (str.Length <= numChars)
            {
                return str;
            }
            return str.Substring(0, numChars);
        }


        public static string Right(this string str, int numChars)
        {
            if (str.Length <= numChars)
            {
                return str;
            }
            return str.Substring(str.Length - numChars);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace ExtensionPractise
{
    internal static class IntExtensions
    {
        public static bool isOdd(this int number) => number % 2 != 0; 

        public static bool isEven(this int number) => number % 2 == 0;

        public static bool isPrime(this int number)
        {
            if (number <= 1) return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }
    }
}

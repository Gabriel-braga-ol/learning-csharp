/*using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.LeetCode
{
    class CanPlaceFlowers
    {
        static void Main(string[] args)
        {
            int[] flowerbed = { 1, 0, 0, 0, 1 };
            int n = 1;
            bool result = CanPlaceFlowersMethod(flowerbed, n);
            Console.WriteLine(result);
        }
        public static bool CanPlaceFlowersMethod(int[] flowerbed, int n)
        {
            if (n == 0) return true;
            for (int i = 0; i < flowerbed.Length; i++)
            {
                if (flowerbed[i] == 0 &&
                    (i == 0 || flowerbed[i - 1] == 0) &&
                    (i == flowerbed.Length - 1 || flowerbed[i + 1] == 0))
                {
                    flowerbed[i] = 1;
                    n--;
                    if (n == 0) return true;
                }
            }
            return false;
        }
    }
}
*/
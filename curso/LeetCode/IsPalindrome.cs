/*using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.LeetCode
{
    class IsPalindrome
    {
        static void Main(string[] args)
        {
            int number = 121;
            bool result = IsPalindromeMethod(number);
            Console.WriteLine(result);
        }

        public static bool IsPalindromeMethod(int x)
        {
            if (x < 0) return false;

            string str = x.ToString();

            for (int i = 0; i < str.Length / 2; i++)
            {
                if (str[i] != str[str.Length - 1 - i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}
*/
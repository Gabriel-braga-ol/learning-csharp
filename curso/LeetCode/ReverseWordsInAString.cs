/*using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.LeetCode
{
    class ReverseWordsInAString
    {
        static void Main(string[] args)
        {
            string s = "  hello world ";
            string reversed = ReverseWords(s);
            Console.WriteLine(reversed);
        }

        public static string ReverseWords(string s)
        {
            string limpo = s.Trim();
            string[] palavras = limpo.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Array.Reverse(palavras);
            return string.Join(' ', palavras);
        }
    }
}
*/
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.LeetCode
{
    class MergeStringsAlternately
    {
        static void Main(string[] args)
        {
            string word1 = "abc";
            string word2 = "pqr";
            MergeStringsAlternately merger = new MergeStringsAlternately();
            string result = merger.MergeAlternately(word1, word2);
            Console.WriteLine(result);
        }
        public string MergeAlternately(string word1, string word2)
        {
            int iteracoes = Math.Max(word1.Length, word2.Length);
            string mescla = string.Empty;

            for (int i = 0; i <= iteracoes; i++)
            {
                if (i < word1.Length)
                {
                    mescla += word1[i];
                }
                if (i < word2.Length)
                {
                    mescla += word2[i];
                }
            }

            return mescla;
        }
    }
}

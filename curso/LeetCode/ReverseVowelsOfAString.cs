/*using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.LeetCode
{
    class ReverseVowelsOfAString
    {
        static void Main(string[] args)
        {
            string s = "IceCream";
            string reversed = ReverseVowels(s);
            Console.WriteLine(reversed);
        }

        public static string ReverseVowels(string s)
        {
            // cria um array de caracteres a partir da string de entrada
            char[] chars = s.ToCharArray();
            HashSet<char> vowels = new HashSet<char> { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' };

            for (int left = 0, right = chars.Length - 1; left < right;)
            {
                // se o caractere da esquerda não for uma vogal, move o ponteiro da esquerda para a direita
                if (!vowels.Contains(chars[left]))
                {
                    left++;
                }
                // se o caractere da direita não for uma vogal, move o ponteiro da direita para a esquerda
                else if (!vowels.Contains(chars[right]))
                {
                    right--;
                }
                else
                {
                    // os dois são vogais: troca e anda com ambos
                    (chars[left], chars[right]) = (chars[right], chars[left]);
                    left++;
                    right--;
                }
            }
            return new string(chars);
        }
    }
}
*/
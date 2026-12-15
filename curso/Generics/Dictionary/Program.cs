/*using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ConsoleApp1.Generics.Dictionary
{
    class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, string> cookies = new Dictionary<string, string>();

            cookies["user"] = "Maria";
            cookies["email"] = "maria@gmail.com";
            cookies["phone"] = "999566658";
            cookies["phone"] = "889546133"; // sobrescreve a chave aanterior - não admite repetições na msm chave

            Console.WriteLine(cookies["email"]);
            Console.WriteLine(cookies["phone"]);

            Console.WriteLine("All cookies: ");
            foreach (KeyValuePair<string, string> item in cookies) // var também funciona
            {
                Console.WriteLine(item.Key + ": " + item.Value);
            }
        }
    }
}
*/
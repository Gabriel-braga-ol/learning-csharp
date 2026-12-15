using System;
using System.Collections.Generic;
using System.Globalization;
/*using System.Text;
using ConsoleApp1.Generics.Entities;
using ConsoleApp1.Generics.Service;

namespace ConsoleApp1.Generics
{
    class Program
    {
        static void Main(string[] args)
        {
            
            PrintService<int> ps = new PrintService<int>();

            Console.Write("How many values? ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                int x = int.Parse(Console.ReadLine());
                ps.AddValue(x);
            }

            ps.Print();
            Console.WriteLine("First: " + ps.First());
            

            
            List<Product> list = new List<Product>();

            Console.Write("Enter N: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                string[] vect = Console.ReadLine().Split(',');
                string name = vect[0];
                double price = double.Parse(vect[1], CultureInfo.InvariantCulture);
                list.Add(new Product(name, price));
            }

            CalculationService cs = new CalculationService();

            Product max = cs.Max(list);
            Console.WriteLine("Max: ");
            Console.WriteLine(max);
            
        }
    }
}
*/
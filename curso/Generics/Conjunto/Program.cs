/*using System;
using System.Collections.Generic;
using System.Text;
using ConsoleApp1.Generics.Conjunto.Entities;

namespace ConsoleApp1.Generics.Conjunto
{
    class Program
    {
        static void Main(string[] args)
        {
            HashSet<string> set = new HashSet<string>();

            set.Add("TV");
            set.Add("Notebook");
            set.Add("Tablet");

            Console.WriteLine(set.Contains("TV")); // usa o GetHashCode para identificar o elemento "TV" e depois usa o Equals para confirmar.

            foreach (string itens in set)
            {
                Console.WriteLine(itens);
            }

            SortedSet<int> a = new SortedSet<int>() { 0, 2, 4, 5, 6, 8, 10 };
            SortedSet<int> b = new SortedSet<int>() { 5, 2, 5, 7, 8, 9, 10 };

            // Union 
            SortedSet<int> c = new SortedSet<int>(a);
            c.UnionWith(b); // tudo que ja tinha no a + o b, sempre mostra os elementos ordenados, não repete valores
            PrintCollection(c);

            // Intersection
            SortedSet<int> d = new SortedSet<int>(a);
            d.IntersectWith(b); // elementos em comum que existem no d(a) e no b
            PrintCollection(d);

            // difference
            SortedSet<int> e = new SortedSet<int>(a);
            e.ExceptWith(b); // exclui os elementos de b em a
            PrintCollection(e);

            HashSet<Product> a = new HashSet<Product>();
            a.Add(new Product("TV", 900.0));
            a.Add(new Product("Notebook", 1200.0));

            HashSet<Point> b = new HashSet<Point>();
            b.Add(new Point(3, 4));
            b.Add(new Point(5, 10));

            Product prod = new Product("Notebook", 1200.0);
            // se os métodos Equals e GetHashCode não forem implementados em Product o resultado será false.
            // Pq as referências de memória são diferentes, msm o conteúdo sendo o msm
            Console.WriteLine(a.Contains(prod));

            // quando o tipo é struct o programa compara por conteúdo e não por referência
            // portanto o retorno será true, mesmo sem a implementação de Equals e GetHashCode
            Point p = new Point(5, 10);
            Console.WriteLine(b.Contains(p));
        }

        static void PrintCollection<T>(IEnumerable<T> collection)
        {
            foreach (T obj in collection)
            {
                Console.Write(obj + " ");
            }

            Console.WriteLine();
        }
    }
}
*/
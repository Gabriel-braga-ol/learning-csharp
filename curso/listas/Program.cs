/*using System;
using System.Collections.Generic;

namespace ConsoleApp1.listas;

public class Program
{
    static void Main(string[] args)
    {
        List<string> list = new List<string>();

        list.Add("Maria");
        list.Add("Alex");
        list.Add("Bob");
        list.Add("Ana");
        list.Insert(2, "Marco");

        foreach (var item in list)
        {
            Console.WriteLine(item);
        }
        Console.WriteLine($"List count: {list.Count}");

        string s1 = list.Find(x => x[0] == 'A'); // função lambda
        Console.WriteLine($"First A: {s1}");
        
        string s2 = list.FindLast(x => x[0] == 'A');
        Console.WriteLine($"Last A: {s2}");
        
        int pos1 = list.FindIndex(x => x[0] == 'A');
        Console.WriteLine($"First position A: {pos1}");
        
        int pos2 = list.FindLastIndex(x => x[0] == 'A');
        Console.WriteLine($"Last position A: {pos2}");
        
        List<string> list2 = list.FindAll(x => x.Length == 5);
        foreach (string item in list2)
        {
            Console.WriteLine(item);
        }
    }   
}*/
/*using System;
using System.Collections.Generic;
using System.Security;
using System.Text;

namespace ConsoleApp1.Arquivos.Stream
{
    class Program
    {
        static void Main(string[] args)
        {
            string path = @"C:\Windows\Temp\file.txt";
            StreamReader sr = null;

            try
            {
                sr = File.OpenText(path);
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    Console.WriteLine(line);
                }
            }
            catch (IOException e)
            {
                Console.WriteLine("An error occurred while reading the file.");
                Console.WriteLine(e.Message);
            }
            finally
            {
                if (sr != null) sr.Close();
            }
        }
    }
}
*/
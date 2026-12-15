/*using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Arquivos
{
    class Program
    {
        static void Main(string[] args)
        {
            string sourceFilePath = @"C:\Windows\Temp\file.txt";
            string destinationFilePath = @"C:\Windows\Temp\file_test.txt";

            try
            {
                FileInfo fileInfo = new FileInfo(sourceFilePath);
                fileInfo.CopyTo(destinationFilePath);

                string[] lines = File.ReadAllLines(destinationFilePath);
                foreach (string line in lines)
                {
                    Console.WriteLine(line);
                }
            }
            catch (IOException e)
            {
                Console.WriteLine("An error occurred while copying the file: " + e.Message);
            }
        }
    }
}
*/
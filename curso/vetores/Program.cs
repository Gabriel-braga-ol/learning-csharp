/*using System.Globalization;

namespace ConsoleApp1.vetores;

public class Program
{
    static void Main(string[] args)
    {
        
        int n = int.Parse(Console.ReadLine()); // no stack da memória
        
        double[] vect =  new double[n]; // cria o vetor na memória 
        double sum = 0.0;
        
        for (int i = 0; i < n; i++)
        {
            vect[i] = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            sum += vect[i];
        }
        
        double average = sum / n;
        Console.WriteLine($"Média: {average.ToString("F2", CultureInfo.InvariantCulture)}");
        
        
        int n =  int.Parse(Console.ReadLine());
        Product[] vect = new Product[n];
        double sum = 0.0;
        
        for (int i = 0; i < n; i++)
        {
            string name =  Console.ReadLine();
            double price = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            vect[i] = new Product { Name = name, Price = price };
            sum += vect[i].Price;
        }
        
        double average = sum / n;
        Console.WriteLine($"Média dos preços: {average.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
*/
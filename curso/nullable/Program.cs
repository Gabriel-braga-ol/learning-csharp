/*
namespace ConsoleApp1.nullable;

public class Program
{
    static void Main(string[] args)
    {
        //double x = null; // erro
        //Nullable<double> x = null;
        // GetValueOrDefault > pega o valor da variável ou o valor padrão, no caso de double é 0.
        // HasValue > se existe ou não um valor : retorna false ou true
        // Value > retorna o valor da variável : se o valor for null, retorn um erro.
        
        /*
        double? x = null;
        double? y = 10.0;

        Console.WriteLine(x.GetValueOrDefault());
        Console.WriteLine(y.GetValueOrDefault());
        
        Console.WriteLine(x.HasValue);
        Console.WriteLine(y.HasValue);

        if (x.HasValue)
        {
            Console.WriteLine(x.Value);
        }
        else
        {
            Console.WriteLine("X is null");
        }
        if (y.HasValue)
        {
            Console.WriteLine(y.Value);
        }
        else
        {
            Console.WriteLine("Y is null");
        }
        

        int? x = null;
        int y = x ?? 10;

        Console.WriteLine(y);

    }
}
*/
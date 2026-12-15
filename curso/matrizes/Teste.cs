/*namespace ConsoleApp1.matrizes;

public class Teste
{
    static void Main(string[] args)
    {
        
        string[,] mat =  new string[3, 2] { {"Um", "Dois"}, {"Três", "Quatro"}, {"Cinco", "Seis"} };
        
        int[,] mat2 = new int[2, 2]  { {1, 2}, {3, 4} };

        Console.WriteLine(mat[0,0]);
        Console.WriteLine(mat2[0,0]);
        
        
        // somar duas matrizes 2x2 e gravar os dados em uma terceira matriz

        int[,] a = new int[2, 2];
        int[,] b = new int[2, 2];
        int[,] c = new int[2, 2];
        
        // atribuindo dados a matriz A
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.WriteLine($"Digite o valor para matriz A({i},{j}): ");
                a[i, j] = int.Parse(Console.ReadLine());
            }
        }
        // atribuindo dados a matriz B
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.WriteLine($"Digite o valor para matriz B({i},{j}): ");
                b[i, j] = int.Parse(Console.ReadLine());
            }
        }
        // soma de matrizes 

        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
               c[i, j] = a[i, j] + b[i, j];
            }
        }
        
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.WriteLine(c[i, j]);
            }
        }
        
    }
}*/
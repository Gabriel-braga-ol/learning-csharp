/*namespace ConsoleApp1.matrizes;

public class Program
{
    static void Main(string[] args)
    {
        
        double[,] mat = new  double[2, 3];

        Console.WriteLine(mat.Length);
        Console.WriteLine(mat.Rank);
        Console.WriteLine(mat.GetLength(0)); // pega o tamanho da primeira dimensão (linha)
        Console.WriteLine(mat.GetLength(1)); // pega o tamanho da segunda dimensão (coluna)
        
        
        int n = int.Parse(Console.ReadLine());
        
        int[,] matriz = new int[n, n];

        for (int i = 0; i < n; i++)
        {
            string[] valores = Console.ReadLine().Split(" ");
            
            for (int j = 0; j < n; j++)
            {
                matriz[i, j] = int.Parse(valores[j]);
            }
        }

        Console.WriteLine("Main Diagonal: ");
        for (int i = 0; i < n; i++)
        {
            Console.Write(matriz[i, i] + " ");
        }

        Console.WriteLine();
        
        int valorNeg = 0;

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (matriz[i, j] < 0)
                {
                    valorNeg++;
                }
            }
        }
        
        Console.WriteLine("Negative numbers: " + valorNeg);
    }
}*/
/*namespace ConsoleApp1.matrizes.exercicio;

public class SomaPares
{
    static void Main(string[] args)
    {
        Console.Write("Linhas:");
        int l =  int.Parse(Console.ReadLine());
        Console.Write("Colunas:");
        int c = int.Parse(Console.ReadLine());
        
        int[,] matriz =  new int[l, c];

        for (int i = 0; i < l; i++)
        {
            string[] valores = Console.ReadLine().Split(" ");

            for (int j = 0; j < c; j++)
            {
                matriz[i, j] = int.Parse(valores[j]);
            }
        }

        int somaPares = 0;
            
        for (int i = 0; i < l; i++)
        {
            for (int j = 0; j < c; j++)
            {
                if (matriz[i, j] % 2 == 0)
                {
                    somaPares += matriz[i, j];
                }
            }
        }
        
        Console.WriteLine($"Soma dos pares: {somaPares}");
        
    }
}*/
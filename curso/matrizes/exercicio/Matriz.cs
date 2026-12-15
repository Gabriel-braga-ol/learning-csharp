/*using System.Text.RegularExpressions;

namespace ConsoleApp1.matrizes.exercicio;

public class Matriz
{
     static void Main(string[] args)
     {
          Console.Write("Linhas: ");
          int n1 = int.Parse(Console.ReadLine());
          Console.Write("Colunas: ");
          int n2 = int.Parse(Console.ReadLine());
          
          int[,] mat = new int[n1, n2];

          for (int i = 0; i < n1; i++)
          {
               string[] valores = Console.ReadLine().Split(" ");
               
               for (int j = 0; j < n2; j++)
               {
                    mat[i, j] = int.Parse(valores[j]);     
               }
          }

          Console.Write("Selecione um número da matriz: ");
          int n3 = int.Parse(Console.ReadLine());

          for (int i = 0; i < n1; i++)
          {
               for (int j = 0; j < n2; j++)
               {
                    if (mat[i, j] == n3)
                    {
                         Console.WriteLine($"Posição: {i}, {j}");
                         if (j - 1 >= 0) // somente a coodernada
                         {
                              Console.WriteLine($"Esquerda: {mat[i, j - 1]}");
                         }

                         if (j + 1 < n2)
                         {
                              Console.WriteLine($"Direita: {mat[i, j + 1]}");
                         }

                         if (i - 1 >= 0)
                         {
                              Console.WriteLine($"Cima: {mat[i - 1, j]}");
                         }

                         if (i + 1 < n2)
                         {
                              Console.WriteLine($"Baixo: {mat[i + 1, j]}");
                         }
                    }
               }
          }
          
     }
}*/
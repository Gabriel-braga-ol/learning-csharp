/*using System;
using System.Globalization;

namespace ConsoleApp1.ex_lista.ex_produto;

public class Program
{
    static void Main(string[] args)
    {
        Console.Write("Quantos produtos serão cadastrados? ");
        int n = int.Parse(Console.ReadLine());

        List<Produto> list = new List<Produto>();

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Produto: #{i + 1}");
            Console.Write("Código: ");
            int codigo = int.Parse(Console.ReadLine());
            Console.Write("Nome: ");
            string nome = Console.ReadLine();
            Console.Write("Preço: ");
            double preco = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            list.Add(new Produto(codigo, nome, preco));
        }

        Console.WriteLine();
        
        Console.Write("Digite o código do produto que receberá aumento: ");
        int codigoProduto = int.Parse(Console.ReadLine());
        
        Produto prod =  list.Find(x => x.Codigo == codigoProduto);

        if (prod != null)
        {
            Console.Write("Digite a porcentagem: ");
            double porcentagem = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            prod.AumentarPreco(porcentagem);
        }
        else
        {
            Console.WriteLine("Código inválido!");
        }

        Console.WriteLine();

        Console.WriteLine("Lista atualizada: ");
        foreach (Produto obj in list)
        {
            Console.WriteLine(obj);
        }
    }
}
*/
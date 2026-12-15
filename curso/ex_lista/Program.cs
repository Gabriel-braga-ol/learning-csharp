/*using System;
using System.Globalization;

namespace ConsoleApp1.ex_lista;

public class Program
{
    static void Main(string[] args)
    {
        Console.Write("Quantos funcionários fora registrados? ");
        int n = int.Parse(Console.ReadLine());
        
        List<Funcionario> list = new List<Funcionario>();

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Funcionário #{i+1}");
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Nome: ");
            string nome = Console.ReadLine();
            Console.Write("Salário: ");
            double salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            list.Add(new Funcionario(id, nome, salario));
        }
        
        Console.Write("Digite o ID do funcionário para receber o aumento: ");
        int idSelecionado = int.Parse(Console.ReadLine());
        
        Funcionario func = list.Find(x => x.IdFuncionario ==  idSelecionado);

        if (func != null)
        {
            Console.Write("Digite a porcentagem: ");
            double porcentagem = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            func.AumentaSalario(porcentagem);
        }
        else
        {
            Console.WriteLine("Esse funcionário não existe!");
        }

        Console.WriteLine("Lista de funcionárois atualizadas: ");
        foreach (Funcionario obj in list)
        {
            Console.WriteLine(obj);
        }
    }
}*/
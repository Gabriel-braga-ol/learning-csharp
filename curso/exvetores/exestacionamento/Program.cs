/*namespace ConsoleApp1.exvetores.exestacionamento;

public class Program
{
    static void Main(string[] args)
    {
        Estacionamento[] vect =  new Estacionamento[12];

        Console.Write("Quantas vagas serão alugadas? ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Aluguel #{i + 1}:");
            Console.Write("Nome: ");
            string nome = Console.ReadLine();
            Console.Write("Placa: ");
            string placa = Console.ReadLine();
            Console.Write("Vaga: ");
            int vaga = int.Parse(Console.ReadLine());
            vect[vaga] = new Estacionamento(nome, placa);
        }

        Console.WriteLine("Vagas ocupadas: ");
        for (int i = 0; i < 12; i++)
        {
            if (vect[i] != null)
            {
                Console.WriteLine($"Vaga #{i}: {vect[i]}");
            }
        }
    }
}*/
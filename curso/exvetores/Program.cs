/*namespace ConsoleApp1.exvetores;

public class Program
{
    static void Main(string[] args)
    {
        Room[] vect =  new Room[10];
        
        Console.Write("Quantos quartos foram alugados? ");
        int n =  int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Rent #{i+1}: {vect[i]}");
            Console.Write("Nome: ");
            string nome = Console.ReadLine();
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Room: ");
            int room = int.Parse(Console.ReadLine());
            vect[room]  = new Room(nome, email);
        }

        Console.WriteLine("Quartos alugados: ");
        for (int i = 0; i < 10; i++)
        {
            if (vect[i] != null)
            {
                Console.WriteLine($"{i}: {vect[i]}");
            }
        }
        
    }
}
*/
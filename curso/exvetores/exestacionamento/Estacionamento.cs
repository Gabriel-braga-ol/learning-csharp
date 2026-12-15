namespace ConsoleApp1.exvetores.exestacionamento;

public class Estacionamento
{
    public string Nome { get; set; }
    public string Placa { get; set; }

    public Estacionamento(string nome, string placa)
    {
        Nome = nome;
        Placa = placa;
    }

    public override string ToString()
    {
        return $"{Nome} - {Placa}";
    }
}
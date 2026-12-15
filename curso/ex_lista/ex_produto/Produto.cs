using System.Globalization;

namespace ConsoleApp1.ex_lista.ex_produto;

public class Produto
{
    public int Codigo  { get; set; }
    public string Nome { get; set; }
    public double Preco { get; set; }

    public Produto(int codigo, string nome, double preco)
    {
        Codigo = codigo;
        Nome = nome;
        Preco = preco;
    }

    public void AumentarPreco(double porcentagem)
    {
        Preco += Preco * porcentagem / 100.0;
    }

    public override string ToString()
    {
        return $"{Codigo} - {Nome} -  {Preco.ToString("F2", CultureInfo.InvariantCulture)}";
    }
}
using System;
using System.Globalization;

namespace ConsoleApp1.ex_lista;

public class Funcionario
{
    public int IdFuncionario { get; set; }
    public string Nome { get; set; }
    public double Salario { get; set; }

    public Funcionario(int idFuncionario, string nome, double salario)
    {
        IdFuncionario = idFuncionario;
        Nome = nome;
        Salario = salario;
    }

    public void AumentaSalario(double porcentagem)
    {
        Salario += Salario * porcentagem / 100.0;
    }

    public override string ToString()
    {
        return $"Id: {IdFuncionario}, Nome: {Nome}, Salario: {Salario.ToString("F2", CultureInfo.InvariantCulture)}";
    }
}
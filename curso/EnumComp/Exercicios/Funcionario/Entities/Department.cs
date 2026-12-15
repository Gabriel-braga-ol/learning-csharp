using System;

namespace ConsoleApp1.EnumComp.Exercicios.Funcionario.Entities;

public class Department
{
    public string Name { get; set; }

    public Department()
    {
        
    }
    
    public Department(string name)
    {
        Name = name;
    }
}
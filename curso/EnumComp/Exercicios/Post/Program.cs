/*using System;
using ConsoleApp1.EnumComp.Exercicios.Post.Entities;

namespace ConsoleApp1.EnumComp.Exercicios.Post;

public class Program
{
    static void Main(string[] args)
    {
        Comment c1 = new Comment("Have a nice day!");
        Comment c2 = new Comment("I could have used a better day");
        Entities.Post p1 = new Entities.Post(
            DateTime.Parse("21/06/2018 13:05:44"),
            "Traveling to New York",
            "I'm going to New York",
            12);
        p1.AddComment(c1);
        p1.AddComment(c2);
        
        Comment c3 = new Comment("What a day!");
        Comment c4 = new Comment("I could have used a better day");
        Entities.Post p2 = new Entities.Post(
            DateTime.Parse("21/06/2018 13:05:44"),
            "Traveling to New York",
            "I'm going to New York",
            12);    
        p2.AddComment(c3);
        p2.AddComment(c4);

        Console.WriteLine(p1);
        Console.WriteLine(p2);
    }
}*/
using System;
using System.Collections.Generic;
using System.Text;
using ConsoleApp1.Abstracao.ExShape.Entities;

namespace ConsoleApp1.Abstracao.ExShape.Entities
{
    abstract class Shapecs
    {
        public Color Color { get; set; }

        public Shapecs(Color color)
        {
            Color = color;
        }

        public abstract double Area();
    }
}

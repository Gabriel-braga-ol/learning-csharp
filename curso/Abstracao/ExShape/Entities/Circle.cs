using System;
using System.Collections.Generic;
using System.Text;
using ConsoleApp1.Abstracao.ExShape.Entities;

namespace ConsoleApp1.Abstracao.ExShape.Entities
{
    class Circle : Shapecs
    {
        public double Radius { get; set; }
        public Circle(double radius, Color color) : base(color)
        {
            Radius = radius;
        }
        public override double Area()
        {
            return Math.PI * Radius * Radius;
        }
    }
}

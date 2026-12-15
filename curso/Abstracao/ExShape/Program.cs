/*using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using ConsoleApp1.Abstracao.ExShape.Entities;

namespace ConsoleApp1.Abstracao.ExShape
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Shapecs> shapes = new List<Shapecs>();

            Console.WriteLine("Enter the number of shapes: ");
            int n = int.Parse(Console.ReadLine());
            
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Shape #{i + 1} data: ");       
                Console.WriteLine("Circle or Rectangle (c/r): ");
                char type = char.Parse(Console.ReadLine());
                Console.WriteLine("Color (Black, Blue, Red): ");
                Color color = Enum.Parse<Color>(Console.ReadLine());

                if (type == 'c')
                {
                    Console.WriteLine($"Enter the radius of shape {i}: ");
                    double radius = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                    shapes.Add(new Circle(radius, color));
                }
                else if (type == 'r')
                {
                    Console.WriteLine($"Enter the width of shape {i + 1}: ");
                    double width = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                    Console.WriteLine($"Enter the height of shape {i + 1}: ");
                    double height = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                    shapes.Add(new Rectangle(width, height, color));
                }
            }

            Console.WriteLine("\nAreas of the shapes:");
            foreach (var shape in shapes)
            {
                Console.WriteLine($"Area: {shape.Area().ToString("F2", CultureInfo.InvariantCulture)}");
            }
        }
    }
}
*/
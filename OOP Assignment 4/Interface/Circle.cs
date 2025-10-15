using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_4.Interface
{
    internal class Circle : ICircle
    {
        public double Radius { get ; set; }
        public double Area { get { return Math.PI * Radius * Radius; } set { } }

        public Circle(double radius)
        {
            Radius = radius;
        }
        public void DisplayShapeInfo()
        {
            Console.WriteLine("Shape: Circle");
            Console.WriteLine($"Radius: {Radius}");
            Console.WriteLine($"Area: {Area:F2}");
            Console.WriteLine(new string('-', 30));
        }
    }
}

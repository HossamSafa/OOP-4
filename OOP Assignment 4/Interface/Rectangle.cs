using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_4.Interface
{
    internal class Rectangle : IRectangle
    {
        public double Width { get ; set; }
        public double Height { get; set; }
        public double Area { get { return Width * Height; } set { } }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }
        public void DisplayShapeInfo()
        {
            Console.WriteLine("Shape: Rectangle");
            Console.WriteLine($"Width: {Width}");
            Console.WriteLine($"Height: {Height}");
            Console.WriteLine($"Area: {Area}");
            Console.WriteLine(new string('-', 30));
        }
    }
}

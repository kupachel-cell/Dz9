using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Dz9tum.Classes
{
    public class Circle : Point
    {
        private double _radius;

        public double Radius
        {
            get { return _radius; }
            set { _radius = value; }
        }

        public Circle(int x, int y, double radius, Color color, bool isVisible = true)
            : base(x, y, color, isVisible)
        {
            _radius = radius;
        }

        public double GetArea()
        {
            return Math.PI * _radius * _radius;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine("Радиус: " + _radius);
            Console.WriteLine("Площадь: " + Math.Round(GetArea(), 2));
        }
    }
}

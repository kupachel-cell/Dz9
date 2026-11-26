using System.Drawing;

namespace Dz9tum.Classes
{
    public class Rectangle : Point
    {
        private double _width;
        private double _height;

        public double Width
        {
            get { return _width; }
            set { _width = value; }
        }

        public double Height
        {
            get { return _height; }
            set { _height = value; }
        }

        public Rectangle(int x, int y, double width, double height, Color color, bool isVisible = true)
            : base(x, y, color, isVisible)
        {
            _width = width;
            _height = height;
        }

        public double GetArea()
        {
            return _width * _height;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine("Ширина: " + _width + ", Высота: " + _height);
            Console.WriteLine("Площадь: " + Math.Round(GetArea(), 2));
        }
    }
}



using System.Drawing;

namespace Dz9tum.Classes
{
    public class Point:Figure
    {
        private float _x;
        private float _y;

        public float x
        {
            get { return _x; }
            set { _x = value; }
        } 
        public float y
        {
            get { return _y; }
            set { _y = value; }
        }
        public Point(float x, float y, Color color, bool isVisible = true)
       : base(color, isVisible)
        {
            _x = x;
            _y = y;
        }
        public override void MoveHorizontal(float dx)
        {
            _x += dx;
        }

        public override void MoveVertucal(float dy)
        {
            _y += dy;
        }


        public override void Display()
        {
            base.Display();
            Console.WriteLine("Координаты центра/точки: (" + _x + "; " + _y + ")");
        }


    }
}

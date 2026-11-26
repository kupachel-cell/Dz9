
using Dz9tum.Interfaces;
using System.Drawing;

namespace Dz9tum.Classes
{
    abstract class Figure:ParamsOfFigure
    {
        private Color _color;
        private bool _isVisible;

        public Color Color
        {
            get { return _color; }
            set { _color = value; }
        }

        public bool IsVisivle
        {
            get { return _isVisible; }
            set { _isVisible = value; }
        }

        protected Figure(Color color, bool isVisible = true)
        {
            _color = color;
            _isVisible = isVisible;
        }

        public virtual void MoveHorizontal(float dx)
        {

        }

        public virtual void MoveVertical(float dy)
        {

        }

        public virtual void ChangeColor(Color newColor) {
            _color = newColor;
        }

        public void ChangeColor(int r, int g, int b)
        {
            _color = Color.FromArgb(r, g, b);
        }


        public bool GetVisibility()
        {
            return _isVisible;
        }

        public virtual void Display()
        {
            Console.WriteLine("Тип фигуры: " + GetType().Name);
            Console.WriteLine("Цвет: " + _color.Name + " (R:" + _color.R + ", G:" + _color.G + ", B:" + _color.B + ")");
            Console.WriteLine("Видимость: " + (_isVisible ? "Видимый" : "Невидимый"));
        }

    }
}

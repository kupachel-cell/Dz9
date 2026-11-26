
using System.Drawing;

namespace Dz9tum.Interfaces
{
    public interface ParamsOfFigure
    {
        void MoveHorizontal(float dx);
        void MoveVertical(float dy);
        void ChangeColor(Color newColor);
        bool GetVisibility();
        void Display();
    }
}

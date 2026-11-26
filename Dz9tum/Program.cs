using Dz9tum.Classes;
using Dz9tum.Interfaces;
using System.Drawing;
using Rectangle = Dz9tum.Classes.Rectangle;
namespace Dz9tum
{
    internal class Program
    {
        static void Ex1()
        {
            string text = "Привет, Мир! АБВ - Я";

            ICipher aCipher = new ACipher();
            string encodedA = aCipher.Encode(text);
            Console.WriteLine($"ACipher шифр:   {encodedA}");
            Console.WriteLine($"ACipher дешифр: {aCipher.Decode(encodedA)}");

            Console.WriteLine();

            ICipher bCipher = new BCipher();
            string encodedB = bCipher.Encode(text);
            Console.WriteLine($"BCipher шифр:   {encodedB}");
            Console.WriteLine($"BCipher дешифр: {bCipher.Decode(encodedB)}");
        }

        static void Ex2()
        {
            Circle circle = new Circle(10, 20, 5.5, Color.Red);
            circle.MoveHorizontal(15);
            circle.ChangeColor(0, 128, 255);
            circle.Display();

            Console.WriteLine(new string('-', 30));

            Rectangle rect = new Rectangle(0, 0, 10, 20, Color.Green, false);
            rect.MoveVertical(-5);
            rect.Display();
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Задание 10.1");
            Ex1();
            Console.ReadKey();
        }
    }
}

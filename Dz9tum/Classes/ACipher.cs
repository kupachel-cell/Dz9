
using Dz9tum.Interfaces;
using System.Text;

namespace Dz9tum.Classes
{
    public class ACipher:ICipher
    {
        private const string Upper = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
        private const string Lower = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
        public string Encode(string text)
        {
            return ShiftText(text, 1);
        }
        public string Decode(string text)
        {
            return ShiftText(text, -1);
        }

        public string ShiftText(string text, int shift)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }
            else
            {
                StringBuilder builder = new StringBuilder();

                for (int i = 0; i < text.Length; i++)
                {
                    char current = text[i];
                    if (Upper.Contains(current))
                    {
                        int index =Upper.IndexOf(current);
                        int newIndex = (index + shift + Upper.Length) % Upper.Length;
                        builder.Append(Upper[newIndex]);
                    }
                    else if(Lower.Contains(current)) {
                        int index = Lower.IndexOf(current);
                        int newIndex = (index + shift + Lower.Length) % Lower.Length;
                        builder.Append(Lower[newIndex]);
                    }
                    else
                    {
                        builder.Append(current);
                    }
                }
                return builder.ToString();

            }
        }
            }
        }

    


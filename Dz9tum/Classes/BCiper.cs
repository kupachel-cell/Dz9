
using Dz9tum.Interfaces;
using System.Text;

namespace Dz9tum.Classes
{
    public class BCipher : ICipher
    {
        private const string Upper = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
        private const string Lower = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";

        public string Encode(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }
            StringBuilder builder = new StringBuilder();

            for (int i = 0; i < text.Length; i++)
            {
                char current = text[i];

                if (Upper.Contains(current))
                {
                    int index = Upper.IndexOf(current);
                    int mirrorIndex = Upper.Length - 1 - index;
                    builder.Append(Upper[mirrorIndex]);
                }
                else if (Lower.Contains(current))
                {
                    int index = Lower.IndexOf(current);
                    int mirrorIndex = Lower.Length - 1 - index;
                    builder.Append(Lower[mirrorIndex]);
                }
                else
                {
                    builder.Append(current);
                }
            }

            return builder.ToString();
        }

        public string Decode(string text)
        {
            return Encode(text);
        }
    }
}
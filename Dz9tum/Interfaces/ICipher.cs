namespace Dz9tum.Interfaces
{
    public interface ICipher
    {
        string Encode(string text);
        string Decode(string text);
    }
}

using Dz9lat.Classes;
namespace Dz9lat.Interface
{
    public interface IGame
    {
        string Name { get; }
        void Play(List<Team> teams);
    }
}

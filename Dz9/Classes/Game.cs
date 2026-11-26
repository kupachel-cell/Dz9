using Dz9lat.Interface;

namespace Dz9lat.Classes
{
    public abstract class Game: IGame
    {
        public abstract string Name { get; }
        protected static readonly Random Random = new Random();

        public virtual void Play(List<Team> teams)
        {
            Console.WriteLine("Начинается испытание: «" +Name+"»");
            List<Team> results = new List<Team>(teams);
            for (int i = results.Count - 1; i > 0; i--)
            {
                int nextRandom = Random.Next(i + 1);
                Team temp = results[i];
                results[i] = results[nextRandom];
                results[nextRandom] = temp;
            }
            for (int i = 0; i < results.Count; i++)
            {
                int points = results.Count - i;
                results[i].AddScore(points);
                Console.WriteLine((i + 1) + " место: " + results[i].Country + " (+" + points + " очков)");
            }

        }
    }
}

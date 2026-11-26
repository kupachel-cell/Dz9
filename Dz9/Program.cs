using Dz9lat.Classes;

namespace Dz9
{
    internal class Program
    {
        static void Ex1()
        {
            BigRaces show =new BigRaces ("Оливье Ганьян");
            show.RegisterTeam(new Team("Россия", 15));
            show.RegisterTeam(new Team("Франция", 15));
            show.RegisterTeam(new Team("Китай", 15));
            show.RegisterTeam(new Team("Казахстан", 15));

            show.AddGame(new BeachTimeGame());
            show.AddGame(new MouseTrapGame());
            show.AddGame(new SeaGame());
            show.AddGame(new FishingGame());
            show.AddGame(new PostmenGame());
            show.AddGame(new WheelOfFortuneGame());

            show.StartShow();

            Console.ReadLine();
        }
        static void Main(string[] args)
        {
            Ex1();
        }
    }
}

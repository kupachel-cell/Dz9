using Dz9lat.Interface;

namespace Dz9lat.Classes
{
    public class BigRaces
    {
        private readonly string _organizer;
        private readonly List<Team> _teams;
        private readonly List<IGame> _games;

        public BigRaces(string organizer)
        {
            _organizer = organizer;
            _teams = new List<Team>();
            _games = new List<IGame>();
        }

        public void RegisterTeam(Team team)
        {
            _teams.Add(team);
        }

        public void AddGame(IGame game)
        {
            _games.Add(game);
        }
        public void StartShow()
        {
            Console.WriteLine("=================================================");
            Console.WriteLine("Добро пожаловать на шоу «Большие Гонки»!");
            Console.WriteLine("Главный организатор: " + _organizer);

            Console.Write("Участники: ");
            for (int i = 0; i < _teams.Count; i++)
            {
                Console.Write(_teams[i].Country + " (" + _teams[i].PlayersCount + " чел.)");
                if (i < _teams.Count - 1)
                {
                    Console.Write(", ");
                }
            }
            foreach (IGame game in _games)
            {
                game.Play(_teams);
            }

            ShowFinalResults();
        }

        private void ShowFinalResults()
        {
            Console.WriteLine("ИТОГОВАЯ ТАБЛИЦА ШОУ «БОЛЬШИЕ ГОНКИ»:");

            List<Team> leaderboard = new List<Team>(_teams);
            leaderboard.Sort(new TeamComparer());

            for (int i = 0; i < leaderboard.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + leaderboard[i].Country + " — " + leaderboard[i].Score + " очков");
            }

            if (leaderboard.Count > 0)
            {
                Console.WriteLine("\nПобедитель сезона: " + leaderboard[0].Country + "!");
            }

        }
    }
}
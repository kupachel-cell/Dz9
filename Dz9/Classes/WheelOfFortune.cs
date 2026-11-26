namespace Dz9lat.Classes
{
    public class WheelOfFortuneGame : Game
    {
        public override string Name
        {
            get { return "Колесо фортуны"; }
        }

        public override void Play(List<Team> teams)
        {
            Console.WriteLine("Спец-правило: победитель этого раунда получает бонус в 5 очков");
            base.Play(teams);

            int luckyIndex = Random.Next(teams.Count);
            teams[luckyIndex].AddScore(2);
            Console.WriteLine("Бонус +5 очков получает команда: " + teams[luckyIndex].Country);
        }
    }
}
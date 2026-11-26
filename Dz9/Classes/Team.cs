namespace Dz9lat.Classes
{
    public class Team
    {
        public string Country { get; private set; }
        public int PlayersCount { get; private set; }
        public int Score { get; private set; }

        public Team(string country, int playersCount)
        {
            if (playersCount != 15)
            {
                throw new ArgumentException("В команде должно быть ровно 15 человек!");
            }

            Country = country;
            PlayersCount = playersCount;
            Score = 0;
        }

        public void AddScore(int points)
        {
            Score += points;
        }
    }
}
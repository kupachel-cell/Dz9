namespace Dz9lat.Classes
{
    public class TeamComparer:IComparer<Team>
    {
        public int Compare(Team x, Team y)
        {
            if (x == null || y == null) return 0;
            return y.Score.CompareTo(x.Score);
        }
    }
}

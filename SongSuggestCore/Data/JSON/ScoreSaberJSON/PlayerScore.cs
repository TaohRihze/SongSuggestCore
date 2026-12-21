namespace ScoreSabersJson
{
    public class PlayerScore
    {
        public Score score { get; set; }
        public LeaderboardInfo leaderboard { get; set; }
        public float acc;
        public float val;
    }

    public class PlayerScorePPv3
    {
        public ScorePPv3 score { get; set; }
        public LeaderboardInfoPPv3 leaderboard { get; set; }
        public float acc;
        public float val;
    }

}

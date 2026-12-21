namespace ScoreSabersJson
{


    public class Difficulty
    {
        public long leaderboardId { get; set; }
        public int difficulty { get; set; }
        public string gameMode { get; set; }
        public string difficultyRaw { get; set; }
    }

    public class DifficultyPPv3
    {
        public long id { get; set; }
        public int difficulty { get; set; }
        public string gameMode { get; set; }
        public string rawDifficulty { get; set; }
    }

}

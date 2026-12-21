namespace ScoreSabersJson
{

    public class PlayerScoreCollection
    {
        public PlayerScore[] playerScores { get; set; }
        public Metadata metadata { get; set; }
    }

    public class PlayerScoreCollectionPPv3
    {
        public PlayerScorePPv3[] data { get; set; }
        public MetadataPPv3 metadata { get; set; }
    }

}

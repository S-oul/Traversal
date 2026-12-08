namespace Game.Scripts
{
    [System.Serializable]
    public struct GameParameters
    {
        public TerrainGenerationType TerrainType;
        public bool IsRanked;
        public int BaseTime;
        public int GainTime;
        public StartPlayerChoice Choice;
    }

    public enum StartPlayerChoice
    {
        Random,
        Blue,
        Red,
    }
}
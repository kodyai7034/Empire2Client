namespace Empire2.Shared.Data
{
    /// <summary>
    /// Data from a game_servers Supabase table row.
    /// Used by ServerListService and ServerSelectUI on the client.
    /// </summary>
    public struct GameServerInfo
    {
        public string Name;
        public string Host;
        public int Port;
        public string Status;       // "online", "offline", "maintenance"
        public int Population;
        public int MaxPopulation;
        public string Region;
        public bool IsTest;

        public bool IsOnline => Status == "online";

        public string PopulationLabel
        {
            get
            {
                if (MaxPopulation <= 0) return "Unknown";
                float ratio = (float)Population / MaxPopulation;
                if (ratio < 0.33f) return "Low";
                if (ratio < 0.66f) return "Medium";
                return "High";
            }
        }
    }
}

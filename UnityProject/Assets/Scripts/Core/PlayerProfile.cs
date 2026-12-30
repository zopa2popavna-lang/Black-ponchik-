using System;

namespace BlackPonchik.Core
{
    [Serializable]
    public sealed class PlayerProfile
    {
        public string playerId;
        public string displayName;
        public int level;
        public int experience;
        public long cash;
        public int reputation;

        public static PlayerProfile CreateDefault()
        {
            return new PlayerProfile
            {
                playerId = Guid.NewGuid().ToString("N"),
                displayName = "Новый житель",
                level = 1,
                experience = 0,
                cash = 500,
                reputation = 0
            };
        }
    }
}

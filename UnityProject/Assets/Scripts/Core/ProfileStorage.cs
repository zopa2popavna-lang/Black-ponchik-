using UnityEngine;

namespace BlackPonchik.Core
{
    public static class ProfileStorage
    {
        private const string ProfileKey = "black_ponchik.player_profile.v1";

        public static PlayerProfile LoadOrCreate()
        {
            if (PlayerPrefs.HasKey(ProfileKey))
            {
                string json = PlayerPrefs.GetString(ProfileKey, string.Empty);
                if (!string.IsNullOrWhiteSpace(json))
                {
                    PlayerProfile loaded = JsonUtility.FromJson<PlayerProfile>(json);
                    if (loaded != null && !string.IsNullOrWhiteSpace(loaded.playerId))
                        return loaded;
                }
            }

            PlayerProfile profile = PlayerProfile.CreateDefault();
            Save(profile);
            return profile;
        }

        public static void Save(PlayerProfile profile)
        {
            if (profile == null)
            {
                Debug.LogWarning("ProfileStorage: profile is null; save skipped.");
                return;
            }

            PlayerPrefs.SetString(ProfileKey, JsonUtility.ToJson(profile));
            PlayerPrefs.Save();
        }

        public static void DeleteLocalProfile()
        {
            PlayerPrefs.DeleteKey(ProfileKey);
            PlayerPrefs.Save();
        }
    }
}

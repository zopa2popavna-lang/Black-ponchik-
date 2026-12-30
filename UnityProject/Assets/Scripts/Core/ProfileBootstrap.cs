using UnityEngine;

namespace BlackPonchik.Core
{
    public sealed class ProfileBootstrap : MonoBehaviour
    {
        public static PlayerProfile Current { get; private set; }

        private void Awake()
        {
            Current = ProfileStorage.LoadOrCreate();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && Current != null)
                ProfileStorage.Save(Current);
        }

        private void OnApplicationQuit()
        {
            if (Current != null)
                ProfileStorage.Save(Current);
        }
    }
}

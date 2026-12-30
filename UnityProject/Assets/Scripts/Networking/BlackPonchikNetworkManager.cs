using Mirror;
using UnityEngine;
using kcp2k;

namespace BlackPonchik.Networking
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(KcpTransport))]
    public sealed class BlackPonchikNetworkManager : NetworkManager
    {
        public const ushort DefaultPort = 7777;
        public const int DefaultMaxPlayers = 16;

        public override void Awake()
        {
            maxConnections = DefaultMaxPlayers;
            dontDestroyOnLoad = true;
            runInBackground = true;
            headlessStartMode = HeadlessStartOptions.AutoStartServer;
            editorAutoStart = false;

            KcpTransport kcp = GetComponent<KcpTransport>();
            kcp.Port = DefaultPort;
            transport = kcp;

            base.Awake();
        }
    }
}

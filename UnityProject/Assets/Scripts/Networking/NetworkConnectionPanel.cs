using Mirror;
using UnityEngine;

namespace BlackPonchik.Networking
{
    /// <summary>
    /// Lightweight connection panel for the first multiplayer prototype.
    /// Replace with the final touch UI when the main menu is implemented.
    /// </summary>
    public sealed class NetworkConnectionPanel : MonoBehaviour
    {
        [SerializeField] private string serverAddress = "127.0.0.1";
        private string statusMessage = "Не подключено";

        private void OnGUI()
        {
            if (NetworkManager.singleton == null)
                return;

            NetworkManager manager = NetworkManager.singleton;
            const int panelWidth = 290;
            const int panelHeight = 210;

            GUILayout.BeginArea(
                new Rect(Screen.width - panelWidth - 16, 16, panelWidth, panelHeight),
                GUI.skin.box);

            GUILayout.Label("BLACK PONCHIK • ONLINE");
            GUILayout.Space(4);

            if (!manager.isNetworkActive)
            {
                GUILayout.Label("Адрес сервера");
                serverAddress = GUILayout.TextField(serverAddress, 64);

                if (GUILayout.Button("Подключиться"))
                {
                    manager.networkAddress = serverAddress.Trim();
                    manager.StartClient();
                    statusMessage = "Подключение...";
                }

                if (GUILayout.Button("Создать тестовый сервер"))
                {
                    manager.StartHost();
                    statusMessage = "Запущен режим Host";
                }
            }
            else
            {
                statusMessage = NetworkServer.active && NetworkClient.isConnected
                    ? "Host: сервер и клиент активны"
                    : NetworkServer.active
                        ? "Выделенный сервер активен"
                        : NetworkClient.isConnected
                            ? "Подключено к серверу"
                            : "Соединение устанавливается";

                GUILayout.Label(statusMessage);

                if (NetworkServer.active)
                    GUILayout.Label($"Игроки: {manager.numPlayers}/{manager.maxConnections}");

                if (GUILayout.Button("Отключиться"))
                {
                    if (NetworkServer.active && NetworkClient.isConnected)
                        manager.StopHost();
                    else if (NetworkServer.active)
                        manager.StopServer();
                    else
                        manager.StopClient();

                    statusMessage = "Отключено";
                }
            }

            GUILayout.EndArea();
        }
    }
}

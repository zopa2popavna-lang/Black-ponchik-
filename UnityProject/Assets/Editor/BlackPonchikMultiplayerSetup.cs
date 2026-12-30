using System.IO;
using BlackPonchik.Networking;
using BlackPonchik.Player;
using kcp2k;
using Mirror;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackPonchik.EditorTools
{
    public static class BlackPonchikMultiplayerSetup
    {
        private const string ScenePath = "Assets/Scenes/CityPrototype.unity";
        private const string PrefabFolder = "Assets/Prefabs";
        private const string PlayerPrefabPath = PrefabFolder + "/NetworkCityPlayer.prefab";

        [MenuItem("BLACK PONCHIK/Setup Multiplayer Prototype")]
        public static void SetupMultiplayerPrototype()
        {
            if (!File.Exists(ScenePath))
                BlackPonchikSceneBuilder.CreateCityPrototypeScene();
            else
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Directory.CreateDirectory(PrefabFolder);
            GameObject playerPrefab = CreateOrLoadPlayerPrefab();

            BlackPonchikNetworkManager manager =
                Object.FindObjectOfType<BlackPonchikNetworkManager>();

            if (manager == null)
            {
                GameObject networkObject = new GameObject("BLACK PONCHIK Network Manager");
                manager = networkObject.AddComponent<BlackPonchikNetworkManager>();
                networkObject.AddComponent<NetworkConnectionPanel>();
            }
            else if (manager.GetComponent<NetworkConnectionPanel>() == null)
            {
                manager.gameObject.AddComponent<NetworkConnectionPanel>();
            }

            manager.playerPrefab = playerPrefab;
            manager.maxConnections = BlackPonchikNetworkManager.DefaultMaxPlayers;
            manager.autoCreatePlayer = true;
            manager.headlessStartMode = HeadlessStartOptions.AutoStartServer;
            manager.editorAutoStart = false;

            KcpTransport transport = manager.GetComponent<KcpTransport>();
            transport.Port = BlackPonchikNetworkManager.DefaultPort;
            manager.transport = transport;

            CreateSpawnPoints();

            GameObject offlinePlayer = GameObject.Find("Player");
            if (offlinePlayer != null)
                offlinePlayer.SetActive(false);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), ScenePath);

            Debug.Log(
                "BLACK PONCHIK: multiplayer prototype configured. " +
                "Use the online panel to host or connect. Server port: 7777.");
        }

        private static void CreateSpawnPoints()
        {
            NetworkStartPosition[] existing = Object.FindObjectsOfType<NetworkStartPosition>();
            Vector3[] positions =
            {
                new Vector3(0f, 1f, 0f),
                new Vector3(3f, 1f, 0f),
                new Vector3(-3f, 1f, 0f),
                new Vector3(0f, 1f, 4f)
            };

            // Preserve any manually placed spawn points and fill only the missing slots.
            for (int i = existing.Length; i < positions.Length; i++)
            {
                GameObject spawn = new GameObject("Network Spawn " + (i + 1));
                spawn.transform.position = positions[i];
                spawn.AddComponent<NetworkStartPosition>();
            }
        }

        private static GameObject CreateOrLoadPlayerPrefab()
        {
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
            if (existing != null)
                return existing;

            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "NetworkCityPlayer";
            player.transform.position = new Vector3(0f, 1f, 0f);
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());

            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.42f;
            controller.center = Vector3.zero;
            controller.stepOffset = 0.3f;

            player.AddComponent<NetworkIdentity>();
            NetworkTransformReliable networkTransform =
                player.AddComponent<NetworkTransformReliable>();
            networkTransform.syncDirection = SyncDirection.ServerToClient;
            networkTransform.coordinateSpace = CoordinateSpace.World;
            networkTransform.syncInterval = 0.05f;
            player.AddComponent<NetworkCityPlayer>();

            GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(player, PlayerPrefabPath);
            Object.DestroyImmediate(player);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            return savedPrefab;
        }
    }
}

using System.Collections.Generic;
using System.IO;
using BlackPonchik.Core;
using BlackPonchik.Input;
using BlackPonchik.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BlackPonchik.EditorTools
{
    public static class BlackPonchikSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/CityPrototype.unity";

        [MenuItem("BLACK PONCHIK/Create City Prototype Scene")]
        public static void CreateCityPrototypeScene()
        {
            Directory.CreateDirectory("Assets/Scenes");

            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateLighting();
            CreateCityBlock();

            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.transform.position = new Vector3(0f, 1.05f, 0f);
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());

            CharacterController characterController = player.AddComponent<CharacterController>();
            characterController.height = 2f;
            characterController.radius = 0.42f;
            characterController.center = Vector3.zero;
            characterController.stepOffset = 0.3f;

            CityCharacterController movement = player.AddComponent<CityCharacterController>();

            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 65f;
            cameraObject.AddComponent<AudioListener>();
            SimpleFollowCamera follow = cameraObject.AddComponent<SimpleFollowCamera>();
            follow.SetTarget(player.transform);
            cameraObject.transform.position = player.transform.position + new Vector3(0f, 6f, -7f);
            cameraObject.transform.LookAt(player.transform.position + Vector3.up);

            Canvas canvas = CreateCanvas();
            VirtualJoystick joystick = CreateJoystick(canvas.transform);
            SetReference(movement, "movementJoystick", joystick);
            SetReference(movement, "cameraTransform", cameraObject.transform);

            CreateTitle(canvas.transform);
            CreateEventSystem();
            new GameObject("Profile Bootstrap").AddComponent<ProfileBootstrap>();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);

            Selection.activeGameObject = player;
            Debug.Log("BLACK PONCHIK: CityPrototype scene created. Press Play to test movement.");
        }

        private static void CreateLighting()
        {
            GameObject lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.48f, 0.5f, 0.54f);
        }

        private static void CreateCityBlock()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "City Ground";
            ground.transform.localScale = new Vector3(8f, 1f, 8f);

            CreateBuilding("Building A", new Vector3(9f, 3f, 5f), new Vector3(5f, 6f, 5f));
            CreateBuilding("Building B", new Vector3(-9f, 2.5f, 7f), new Vector3(5f, 5f, 5f));
            CreateBuilding("Building C", new Vector3(8f, 2f, -10f), new Vector3(6f, 4f, 5f));
            CreateBuilding("Building D", new Vector3(-10f, 3f, -9f), new Vector3(5f, 6f, 6f));
            CreateBuilding("Shop Placeholder", new Vector3(0f, 1.5f, 17f), new Vector3(8f, 3f, 5f));
        }

        private static void CreateBuilding(string objectName, Vector3 position, Vector3 scale)
        {
            GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
            building.name = objectName;
            building.transform.position = position;
            building.transform.localScale = scale;
        }

        private static Canvas CreateCanvas()
        {
            GameObject canvasObject = new GameObject(
                "Mobile UI", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));

            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        private static VirtualJoystick CreateJoystick(Transform parent)
        {
            GameObject backgroundObject = CreateUiObject("Joystick Background", parent);
            RectTransform backgroundRect = backgroundObject.GetComponent<RectTransform>();
            backgroundRect.anchorMin = Vector2.zero;
            backgroundRect.anchorMax = Vector2.zero;
            backgroundRect.pivot = new Vector2(0.5f, 0.5f);
            backgroundRect.anchoredPosition = new Vector2(175f, 175f);
            backgroundRect.sizeDelta = new Vector2(150f, 150f);

            Image backgroundImage = backgroundObject.AddComponent<Image>();
            backgroundImage.color = new Color(0.05f, 0.06f, 0.08f, 0.55f);

            GameObject handleObject = CreateUiObject("Joystick Handle", backgroundObject.transform);
            RectTransform handleRect = handleObject.GetComponent<RectTransform>();
            handleRect.anchorMin = new Vector2(0.5f, 0.5f);
            handleRect.anchorMax = new Vector2(0.5f, 0.5f);
            handleRect.pivot = new Vector2(0.5f, 0.5f);
            handleRect.sizeDelta = new Vector2(62f, 62f);

            Image handleImage = handleObject.AddComponent<Image>();
            handleImage.color = new Color(1f, 1f, 1f, 0.85f);

            VirtualJoystick joystick = backgroundObject.AddComponent<VirtualJoystick>();
            SerializedObject serializedJoystick = new SerializedObject(joystick);
            serializedJoystick.FindProperty("background").objectReferenceValue = backgroundRect;
            serializedJoystick.FindProperty("handle").objectReferenceValue = handleRect;
            serializedJoystick.ApplyModifiedPropertiesWithoutUndo();
            return joystick;
        }

        private static GameObject CreateUiObject(string objectName, Transform parent)
        {
            GameObject uiObject = new GameObject(objectName, typeof(RectTransform));
            uiObject.transform.SetParent(parent, false);
            return uiObject;
        }

        private static void CreateTitle(Transform parent)
        {
            GameObject titleObject = CreateUiObject("Game Title", parent);
            RectTransform rect = titleObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -35f);
            rect.sizeDelta = new Vector2(900f, 70f);

            Text title = titleObject.AddComponent<Text>();
            title.text = "BLACK PONCHIK  |  CITY PROTOTYPE";
            // Unity 6 uses LegacyRuntime.ttf for the built-in runtime font.
            // Keep the older resource name as a fallback for older editor installs.
            title.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (title.font == null)
                title.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            title.fontSize = 34;
            title.alignment = TextAnchor.MiddleCenter;
            title.color = Color.white;
            title.raycastTarget = false;
        }

        private static void CreateEventSystem()
        {
            if (Object.FindObjectOfType<EventSystem>() != null)
                return;

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        private static void SetReference(Object target, string propertyName, Object value)
        {
            SerializedObject serialized = new SerializedObject(target);
            serialized.FindProperty(propertyName).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            List<EditorBuildSettingsScene> scenes =
                new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);

            for (int i = 0; i < scenes.Count; i++)
            {
                if (scenes[i].path == scenePath)
                    return;
            }

            scenes.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}

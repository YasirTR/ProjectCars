using System.IO;
using CarsTrainer.TrafficRacer;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace CarsTrainer.TrafficRacerEditor
{
    public static class TrafficRacerSceneBuilder
    {
        const string Root = "Assets/TrafficRacer";
        public const string ScenePath = "Assets/Scenes/TrafficRacer.unity";

        [MenuItem("Tools/Cars Trainer/Create TrafficRacer Scene")]
        public static void Create()
        {
            if (File.Exists(ScenePath)) throw new System.InvalidOperationException("TrafficRacer already exists. Open the existing scene.");
            for (int i = 0; i < SceneManager.sceneCount; i++)
                if (SceneManager.GetSceneAt(i).isDirty) throw new System.InvalidOperationException("Save the open scene before creating TrafficRacer.");
            Directory.CreateDirectory(Root + "/Materials");
            Directory.CreateDirectory(Root + "/Prefabs");
            AssetDatabase.Refresh();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var asphalt = Material("Asphalt", new Color(0.12f, 0.14f, 0.17f));
            var white = Material("LaneWhite", new Color(0.88f, 0.89f, 0.83f));
            var shoulder = Material("Shoulder", new Color(0.6f, 0.64f, 0.62f));
            var grass = Material("Ground", new Color(0.26f, 0.38f, 0.29f));
            var yellow = Material("EdgeYellow", new Color(1f, 0.7f, 0.12f));
            var playerPaint = Material("PlayerBlue", new Color(0.04f, 0.54f, 0.9f));
            var glass = Material("Glass", new Color(0.045f, 0.1f, 0.15f));
            var tire = Material("Tires", new Color(0.04f, 0.045f, 0.055f));
            var red = Material("TailLights", new Color(0.95f, 0.08f, 0.035f));
            var colors = new[] { Material("TrafficOrange", new Color(0.94f, 0.36f, 0.09f)),
                Material("TrafficIvory", new Color(0.83f, 0.83f, 0.7f)), Material("TrafficRed", new Color(0.65f, 0.12f, 0.16f)),
                Material("TrafficTeal", new Color(0.06f, 0.48f, 0.45f)) };

            var game = new GameObject("TrafficRacerGame").AddComponent<TrafficRacerGame>();
            var playerGo = new GameObject("TrafficPlayer");
            playerGo.transform.position = new Vector3(-1.75f, 0.8f, 0);
            ConfigureBody(playerGo.AddComponent<Rigidbody>());
            playerGo.AddComponent<BoxCollider>().size = new Vector3(1.8f, 1.4f, 4.2f);
            var player = playerGo.AddComponent<TrafficPlayerVehicle>();
            var visual = new GameObject("Visual").transform;
            visual.SetParent(playerGo.transform, false);
            Cube("Body", visual, Vector3.zero, new Vector3(1.8f, 0.8f, 4.2f), playerPaint);
            Cube("Cabin", visual, new Vector3(0, 0.62f, -0.35f), new Vector3(1.55f, 0.6f, 1.9f), glass);
            for (int x = -1; x <= 1; x += 2)
            {
                Cube("RearLight", visual, new Vector3(x * 0.6f, 0.06f, -2.12f), new Vector3(0.38f, 0.18f, 0.07f), red);
                for (int z = -1; z <= 1; z += 2)
                    Cube("Wheel", visual, new Vector3(x * 0.9f, -0.37f, z * 1.3f), new Vector3(0.25f, 0.6f, 0.8f), tire);
            }

            ConfigureVehicle(player);
            // Save an independent prefab before assigning scene-only references.
            PrefabUtility.SaveAsPrefabAsset(playerGo, Root + "/Prefabs/TrafficPlayer.prefab");
            game.player = player;
            player.game = game;

            var trafficGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            trafficGo.name = "TrafficCube";
            trafficGo.transform.localScale = new Vector3(1.85f, 1.5f, 4.4f);
            trafficGo.GetComponent<BoxCollider>().isTrigger = true;
            ConfigureBody(trafficGo.AddComponent<Rigidbody>());
            trafficGo.AddComponent<TrafficVehicle>();
            trafficGo.GetComponent<Renderer>().sharedMaterial = colors[0];
            var trafficPrefab = PrefabUtility.SaveAsPrefabAsset(trafficGo, Root + "/Prefabs/TrafficCube.prefab");
            Object.DestroyImmediate(trafficGo);
            var traffic = new GameObject("TrafficPool").AddComponent<TrafficSpawner>();
            traffic.game = game;
            traffic.vehiclePrefab = trafficPrefab.GetComponent<TrafficVehicle>();
            traffic.vehicleColors = colors;
            game.traffic = traffic;

            var road = new GameObject("EndlessRoad").AddComponent<EndlessRoad>();
            road.game = game;
            road.segments = new Transform[10];
            for (int i = 0; i < road.segments.Length; i++)
            {
                var segment = new GameObject("RoadSegment_" + i.ToString("00")).transform;
                segment.SetParent(road.transform, false);
                road.segments[i] = segment;
                Cube("Ground", segment, new Vector3(0, -0.3f, 0), new Vector3(150, 0.2f, 60), grass);
                Cube("Asphalt", segment, new Vector3(0, -0.1f, 0), new Vector3(14, 0.2f, 60), asphalt);
                for (int side = -1; side <= 1; side += 2)
                {
                    Cube("Shoulder", segment, new Vector3(side * 7.7f, -0.04f, 0), new Vector3(1.4f, 0.15f, 60), shoulder);
                    Cube("EdgeLine", segment, new Vector3(side * 6.9f, 0.02f, 0), new Vector3(0.13f, 0.035f, 60), yellow);
                    Cube("Barrier", segment, new Vector3(side * 8.5f, 0.5f, 0), new Vector3(0.24f, 0.45f, 60), white);
                }
                for (int lane = -1; lane <= 1; lane++)
                    for (int dash = 0; dash < 6; dash++)
                        Cube("LaneDash", segment, new Vector3(lane * 3.5f, 0.02f, -27.5f + dash * 10), new Vector3(0.14f, 0.035f, 5), white);
            }
            road.ResetRoad();
            game.road = road;

            var cameraGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraGo.tag = "MainCamera";
            var camera = cameraGo.GetComponent<Camera>();
            camera.fieldOfView = 65;
            camera.farClipPlane = 360;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.55f, 0.7f, 0.8f);
            var follow = cameraGo.AddComponent<TrafficFollowCamera>();
            follow.target = player.transform;
            follow.Snap();
            game.followCamera = follow;
            var light = new GameObject("Sun").AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.4f;
            light.shadows = LightShadows.Soft;
            light.transform.rotation = Quaternion.Euler(48, -30, 0);
            RenderSettings.sun = light;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.65f, 0.7f, 0.78f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = camera.backgroundColor;
            RenderSettings.fogStartDistance = 160;
            RenderSettings.fogEndDistance = 335;
            CreateHud(game);
            ConfigureTouchControls();
            ConfigureHudFont();
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = game.gameObject;
            Debug.Log("TrafficRacer ready: open Assets/Scenes/TrafficRacer.unity and press Play.");
        }

        public static void MigrateToCarMovement()
        {
            var game = Object.FindFirstObjectByType<TrafficRacerGame>();
            if (game == null || SceneManager.GetActiveScene().path != ScenePath)
                throw new System.InvalidOperationException("Open TrafficRacer first.");
            ConfigureVehicle(game.player);
            foreach (var segment in game.road.segments)
                foreach (Transform child in segment)
                    if ((child.name == "Asphalt" || child.name == "Barrier") && child.GetComponent<BoxCollider>() == null)
                        child.gameObject.AddComponent<BoxCollider>();
            string oldPath = Root + "/Prefabs/ArcadePlayer.prefab";
            string path = Root + "/Prefabs/TrafficPlayer.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(oldPath) != null) AssetDatabase.MoveAsset(oldPath, path);
            PrefabUtility.SaveAsPrefabAsset(game.player.gameObject, path);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
            AssetDatabase.SaveAssets();
        }

        static void ConfigureVehicle(TrafficPlayerVehicle player)
        {
            var go = player.gameObject;
            go.name = "TrafficPlayer";
            var stats = go.GetComponent<Stats>();
            if (stats == null)
            {
                stats = go.AddComponent<Stats>();
                stats.maxSpeed = 180; stats.torque = 1800; stats.grip = 25; stats.health = new float[4];
                
            }
            var movement = go.GetComponent<CarsMovement>();
            if (movement == null) movement = go.AddComponent<CarsMovement>();
            movement.miniGameControls = true;
            movement.stats = stats;
            movement.rb = go.GetComponent<Rigidbody>();
            var body = movement.rb;
            body.isKinematic = false;
            body.useGravity = true;
            body.mass = 1200;
            body.centerOfMass = new Vector3(0, -0.45f, 0);
            body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            go.GetComponent<BoxCollider>().size = new Vector3(1.8f, 0.8f, 4.2f);
            movement.frontLeft = Wheel(go.transform, "FrontLeftCollider", -0.85f, 1.3f);
            movement.frontRight = Wheel(go.transform, "FrontRightCollider", 0.85f, 1.3f);
            movement.rearLeft = Wheel(go.transform, "RearLeftCollider", -0.85f, -1.3f);
            movement.rearRight = Wheel(go.transform, "RearRightCollider", 0.85f, -1.3f);
            player.movement = movement;
            player.stats = stats;
            EditorUtility.SetDirty(player);
        }

        static WheelCollider Wheel(Transform parent, string name, float x, float z)
        {
            var child = parent.Find(name);
            if (child == null) { child = new GameObject(name).transform; child.SetParent(parent, false); }
            child.localPosition = new Vector3(x, -0.25f, z);
            var wheel = child.GetComponent<WheelCollider>();
            if (wheel == null) wheel = child.gameObject.AddComponent<WheelCollider>();
            wheel.radius = 0.35f;
            wheel.suspensionDistance = 0.25f;
            wheel.mass = 25;
            var spring = wheel.suspensionSpring;
            spring.spring = 35000; spring.damper = 4500; spring.targetPosition = 0.5f;
            wheel.suspensionSpring = spring;
            return wheel;
        }

        static void ConfigureBody(Rigidbody body)
        {
            body.isKinematic = true;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            body.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
        }

        public static void ConfigureHudFont()
        {
            const string path = Root + "/TrafficRacerFont.asset";
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (font == null)
            {
                var source = AssetDatabase.LoadAssetAtPath<Font>("Assets/TextMesh Pro/Fonts/LiberationSans.ttf");
                font = TMP_FontAsset.CreateFontAsset(source, 64, 8,
                    UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024);
                font.name = "TrafficRacerFont";
                string characters = "çÇğĞıİöÖşŞüÜ↑↓←→";
                for (int i = 32; i < 127; i++) characters += (char)i;
                font.TryAddCharacters(characters);
                font.atlasPopulationMode = AtlasPopulationMode.Static;
                AssetDatabase.CreateAsset(font, path);
                AssetDatabase.AddObjectToAsset(font.material, font);
                foreach (var texture in font.atlasTextures) AssetDatabase.AddObjectToAsset(texture, font);
            }
            var hud = Object.FindFirstObjectByType<TrafficRacerHud>();
            foreach (var label in hud.GetComponentsInChildren<TMP_Text>(true))
            {
                label.font = font;
                EditorUtility.SetDirty(label);
            }
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }

        static Material Material(string name, Color color)
        {
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.name = name;
            material.color = color;
            material.SetFloat("_Smoothness", 0.15f);
            AssetDatabase.CreateAsset(material, Root + "/Materials/" + name + ".mat");
            return material;
        }

        static GameObject Cube(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            if (name != "Asphalt" && name != "Barrier") Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 size, Vector2 position)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return rect;
        }

        static TMP_Text Label(string name, Transform parent, string text, Vector2 anchor, Vector2 size, Vector2 position, float fontSize)
        {
            var label = Rect(name, parent, anchor, size, position).gameObject.AddComponent<TextMeshProUGUI>();
            label.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            label.text = text;
            label.fontSize = fontSize;
            label.color = Color.white;
            label.raycastTarget = false;
            label.alignment = TextAlignmentOptions.Center;
            return label;
        }

        static void CreateHud(TrafficRacerGame game)
        {
            var canvasGo = new GameObject("TrafficRacerHUD", typeof(Canvas), typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            var hud = canvasGo.AddComponent<TrafficRacerHud>();
            hud.game = game;
            game.hud = hud;
            var strip = Rect("Readouts", canvasGo.transform, new Vector2(0, 1), new Vector2(330, 92), new Vector2(20, -20));
            strip.gameObject.AddComponent<UnityEngine.UI.Image>().color = new Color(0.025f, 0.045f, 0.07f, 0.88f);
            strip.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
            hud.speedLabel = Label("Speed", strip, "108 km/h", new Vector2(0, 1), new Vector2(165, 90), Vector2.zero, 30);
            hud.distanceLabel = Label("Distance", strip, "0 m", new Vector2(1, 1), new Vector2(165, 90), Vector2.zero, 30);
            var controls = Label("Controls", canvasGo.transform, "W / ↑  Gaz     S / ↓  Fren     A D / ← →  Direksiyon", new Vector2(0.5f, 0), new Vector2(850, 55), new Vector2(0, 20), 23);
            controls.outlineWidth = 0.2f;
            var panel = Rect("GameOverPanel", canvasGo.transform, new Vector2(0.5f, 0.5f), new Vector2(440, 290), Vector2.zero);
            panel.gameObject.AddComponent<UnityEngine.UI.Image>().color = new Color(0.025f, 0.045f, 0.07f, 0.96f);
            hud.gameOverPanel = panel.gameObject;
            Label("GameOverTitle", panel, "Oyun Bitti", new Vector2(0.5f, 1), new Vector2(400, 70), new Vector2(0, -25), 42);
            hud.finalDistanceLabel = Label("FinalDistance", panel, "Mesafe: 0 m", new Vector2(0.5f, 0.5f), new Vector2(400, 50), new Vector2(0, 15), 27);
            var buttonRect = Rect("RestartButton", panel, new Vector2(0.5f, 0), new Vector2(350, 64), new Vector2(0, 30));
            var buttonImage = buttonRect.gameObject.AddComponent<UnityEngine.UI.Image>();
            buttonImage.color = new Color(0.04f, 0.43f, 0.67f);
            hud.restartButton = buttonRect.gameObject.AddComponent<UnityEngine.UI.Button>();
            hud.restartButton.targetGraphic = buttonImage;
            Label("RestartLabel", buttonRect, "Yeniden Başlat  [R]", new Vector2(0.5f, 0.5f), new Vector2(340, 60), Vector2.zero, 27);
            panel.gameObject.SetActive(false);
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        [MenuItem("Tools/Cars Trainer/Configure TrafficRacer Touch Controls")]
        public static void ConfigureTouchControls()
        {
            var hud = Object.FindFirstObjectByType<TrafficRacerHud>();
            if (hud == null || SceneManager.GetActiveScene().path != ScenePath && SceneManager.GetActiveScene().path != "")
                throw new System.InvalidOperationException("Open the TrafficRacer scene first.");
            var safeArea = hud.transform.Find("SafeArea") as RectTransform;
            if (safeArea == null)
            {
                var existing = new Transform[hud.transform.childCount];
                for (int i = 0; i < existing.Length; i++) existing[i] = hud.transform.GetChild(i);
                safeArea = Stretch("SafeArea", hud.transform);
                safeArea.gameObject.AddComponent<TrafficSafeArea>();
                foreach (var child in existing) child.SetParent(safeArea, false);
            }
            var hint = safeArea.Find("Controls").GetComponent<TMP_Text>();
            hint.text = "W / S  Gaz / Fren\nA / D  Direksiyon";
            hint.fontSize = 18;
            hint.rectTransform.sizeDelta = new Vector2(360, 55);
            hud.keyboardHint = hint.gameObject;
            var touchRoot = safeArea.Find("TouchControls") as RectTransform;
            if (touchRoot == null) touchRoot = Stretch("TouchControls", safeArea);
            var controls = touchRoot.GetComponent<TouchDrivingControls>();
            if (controls == null) controls = touchRoot.gameObject.AddComponent<TouchDrivingControls>();
            controls.left = TouchButton("LeftButton", touchRoot, "←\nSOL", false, 22, new Color(0.07f, 0.16f, 0.24f, 0.9f));
            controls.right = TouchButton("RightButton", touchRoot, "→\nSAĞ", false, 156, new Color(0.07f, 0.16f, 0.24f, 0.9f));
            controls.brake = TouchButton("BrakeButton", touchRoot, "FREN", true, -156, new Color(0.5f, 0.12f, 0.09f, 0.9f));
            controls.throttle = TouchButton("ThrottleButton", touchRoot, "GAZ", true, -22, new Color(0.03f, 0.34f, 0.28f, 0.9f));
            hud.touchControls = controls;
            hud.game.player.touchControls = controls;
            hud.gameOverPanel.transform.SetAsLastSibling();
            var module = Object.FindFirstObjectByType<InputSystemUIInputModule>();
            if (module == null) throw new System.InvalidOperationException("TrafficRacer requires an InputSystemUIInputModule.");
            module.pointerBehavior = UIPointerBehavior.SingleMouseOrPenButMultiTouchAndTrack;
            EditorUtility.SetDirty(hud);
            EditorUtility.SetDirty(hud.game.player);
            EditorUtility.SetDirty(module);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }

        static RectTransform Stretch(string name, Transform parent)
        {
            var rect = Rect(name, parent, Vector2.zero, Vector2.zero, Vector2.zero);
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        static TouchHoldButton TouchButton(string name, Transform parent, string text, bool right, float x, Color color)
        {
            var rect = parent.Find(name) as RectTransform;
            if (rect == null) rect = Rect(name, parent, new Vector2(right ? 1 : 0, 0), new Vector2(120, 112), new Vector2(x, 28));
            var image = rect.GetComponent<UnityEngine.UI.Image>();
            if (image == null) image = rect.gameObject.AddComponent<UnityEngine.UI.Image>();
            image.color = color;
            image.raycastTarget = true;
            var hold = rect.GetComponent<TouchHoldButton>();
            if (hold == null) hold = rect.gameObject.AddComponent<TouchHoldButton>();
            hold.idleColor = color;
            hold.pressedColor = Color.Lerp(color, Color.white, 0.35f);
            var label = rect.GetComponentInChildren<TMP_Text>();
            if (label == null)
                label = Label("Label", rect, text, new Vector2(0.5f, 0.5f), new Vector2(112, 104), Vector2.zero, 28);
            label.text = text;
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Root + "/TrafficRacerFont.asset");
            if (font != null) label.font = font;
            EditorUtility.SetDirty(hold);
            return hold;
        }
    }
}

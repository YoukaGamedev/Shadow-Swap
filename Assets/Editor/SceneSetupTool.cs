using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using System.Collections.Generic;
using System.Linq;
using ShadowSwap.Core;
using ShadowSwap.Player;
using ShadowSwap.Interactables;
using ShadowSwap.Hazards;
using ShadowSwap.UI;
using ShadowSwap.Effects;

namespace ShadowSwap.EditorTools
{
    public static class SceneSetupTool
    {
        private const string ScenesFolder = "Assets/Scenes";
        private static readonly Dictionary<string, Sprite> SquareCache = new Dictionary<string, Sprite>();

        [MenuItem("Shadow Swap/Setup/Generate All Scenes", priority = 0)]
        public static void GenerateAllScenes()
        {
            System.IO.Directory.CreateDirectory(ScenesFolder);

            string mainMenuPath = BuildMainMenuScene();
            string level1Path = BuildLevel1Scene();

            RegisterBuildScenes(mainMenuPath, level1Path);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Shadow Swap", "MainMenu.unity dan Level1.unity berhasil dibuat dan didaftarkan di Build Settings.", "OK");
        }

        private static void RegisterBuildScenes(params string[] scenePaths)
        {
            EditorBuildSettings.scenes = scenePaths
                .Select(p => new EditorBuildSettingsScene(p, true))
                .ToArray();
        }

        private static string BuildMainMenuScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateCamera(new Color(0.05f, 0.05f, 0.08f));
            CreateEventSystem();
            CreateBootstrap();

            GameObject canvasGO = CreateCanvas("MainMenuCanvas");
            MainMenuUI menuUI = canvasGO.AddComponent<MainMenuUI>();
            SetField(menuUI, "firstLevelSceneName", "Level1");

            CreateLabel(canvasGO.transform, "Title", "SHADOW SWAP", new Vector2(0f, 260f), 64, new Color(0.55f, 0.78f, 1f));
            CreateLabel(canvasGO.transform, "Subtitle", "2D Puzzle Stealth Platformer", new Vector2(0f, 190f), 24, Color.gray);

            Button startButton = CreateButton(canvasGO.transform, "StartButton", "START", new Vector2(0f, 20f));
            UnityEventTools.AddPersistentListener(startButton.onClick, menuUI.OnStartPressed);

            Button quitButton = CreateButton(canvasGO.transform, "QuitButton", "QUIT", new Vector2(0f, -60f));
            UnityEventTools.AddPersistentListener(quitButton.onClick, menuUI.OnQuitPressed);

            string path = $"{ScenesFolder}/MainMenu.unity";
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        private static string BuildLevel1Scene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Camera cam = CreateCamera(new Color(0.08f, 0.09f, 0.12f));
            cam.gameObject.AddComponent<CameraFollow2D>();
            CreateGlobalVolume();
            CreateEventSystem();
            CreateBootstrap();

            PhysicalBodyController physical = CreatePhysicalBody(new Vector2(-1f, 1f));
            ShadowBodyController shadow = CreateShadowBody(new Vector2(0f, 1f));

            GameObject swapGO = new GameObject("SwapController");
            CharacterSwapController swap = swapGO.AddComponent<CharacterSwapController>();
            SetField(swap, "physicalBody", physical);
            SetField(swap, "shadowBody", shadow);

            GameObject flowGO = new GameObject("LevelFlow");
            LevelFlowController flow = flowGO.AddComponent<LevelFlowController>();
            SetField(flow, "nextSceneName", "MainMenu");
            SetField(flow, "isLastLevel", true);
            SetField(flow, "mainMenuSceneName", "MainMenu");

            BuildLevel1Layout(physical, shadow);

            GameObject canvasGO = CreateCanvas("HudCanvas");
            BuildAvatarUI(canvasGO.transform);
            BuildPauseMenu(canvasGO.transform);

            string path = $"{ScenesFolder}/Level1.unity";
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        private static void BuildLevel1Layout(PhysicalBodyController physical, ShadowBodyController shadow)
        {
            Color groundColor = new Color(0.18f, 0.19f, 0.22f);
            Color wallColor = new Color(0.15f, 0.16f, 0.19f);
            Color neonBlue = new Color(0.2f, 0.6f, 1f);
            Color neonRed = new Color(1f, 0.25f, 0.25f);

            CreateSolid("GroundFloor", new Vector2(13.5f, -0.75f), new Vector2(34f, 1.5f), groundColor, "Ground", false);

            CreateSolid("RoomWall_Right", new Vector2(14f, 3f), new Vector2(0.5f, 6f), wallColor, "Ground", false);
            CreateSolid("RoomFloor", new Vector2(10f, 0.25f), new Vector2(8f, 0.5f), groundColor, "Ground", false);

            GameObject ventWall = CreateSolid("VentWall_Left", new Vector2(6f, 2.2f), new Vector2(0.5f, 3.6f), wallColor, "VentWall", false);
            NarrowVent vent = CreateTriggerZone("NarrowVent", new Vector2(6f, 0.7f), new Vector2(0.6f, 1f), new Color(0.3f, 0.6f, 0.9f, 0.25f)).AddComponent<NarrowVent>();
            SetField(vent, "highlightRenderer", vent.GetComponent<SpriteRenderer>());

            GameObject laserGO = new GameObject("Laser_Room");
            laserGO.transform.position = new Vector3(6.5f, 1f, 0f);
            LineRenderer lr = laserGO.AddComponent<LineRenderer>();
            lr.startWidth = 0.06f;
            lr.endWidth = 0.06f;
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = neonRed;
            lr.endColor = neonRed;
            lr.positionCount = 2;
            LaserHazard laser = laserGO.AddComponent<LaserHazard>();
            SetField(laser, "direction", new Vector2(1f, 0f));
            SetField(laser, "maxDistance", 8f);
            SetField(laser, "hitLayers", (LayerMask)LayerMask.GetMask("PhysicalBody", "ShadowBody", "Ground"));
            SetField(laser, "lineRenderer", lr);

            GameObject stairsButtonReceiver = CreateSolid("StairsButtonReceiver", new Vector2(13.6f, 1f), new Vector2(0.4f, 0.4f), neonBlue, "Default", true);
            StairsMechanism stairsMechanism = new GameObject("StairsMechanism").AddComponent<StairsMechanism>();

            GameObject stairsObject = new GameObject("Stairs");
            stairsObject.transform.position = new Vector3(15f, 0f, 0f);
            Color stepColor = new Color(0.3f, 0.32f, 0.36f);
            int stepCount = 6;
            for (int i = 0; i < stepCount; i++)
            {
                GameObject step = CreateSolid($"Step_{i}", new Vector2(15f + i * 0.9f, i * 1f + 0.5f), new Vector2(1.1f, 0.4f), stepColor, "Ground", false);
                step.transform.SetParent(stairsObject.transform, true);
            }
            stairsObject.SetActive(false);
            SetField(stairsMechanism, "stairsObject", stairsObject);

            UnityEvent_AddPersistent(laser, "onShadowPassThrough", stairsMechanism, "Deploy");

            CreateSolid("Keycard", new Vector2(10f, 0.9f), new Vector2(0.5f, 0.4f), new Color(1f, 0.85f, 0.2f), "Default", true)
                .AddComponent<KeyCardPickup>();

            GameObject upperLedge = CreateSolid("UpperLedge", new Vector2(17f, 6f), new Vector2(4f, 0.5f), groundColor, "Ground", false);

            PressureButton heavyDoorButton = CreateTriggerZone("HeavyDoorButton", new Vector2(17f, 6.4f), new Vector2(0.6f, 0.3f), new Color(1f, 0.3f, 0.3f, 0.5f))
                .AddComponent<PressureButton>();

            GameObject heavyDoorGO = CreateSolid("HeavyDoor_Roof", new Vector2(10f, 6f), new Vector2(8f, 0.5f), wallColor, "Ground", false);
            HeavyDoor heavyDoor = heavyDoorGO.AddComponent<HeavyDoor>();
            SetField(heavyDoor, "openOffset", new Vector3(0f, 3.5f, 0f));

            UnityEvent_AddPersistent(heavyDoorButton, "onActivated", heavyDoor, "Open");
            UnityEvent_AddPersistent(heavyDoorButton, "onActivated", laser, "Disable");

            CreateSolid("ExitWall", new Vector2(24f, 1f), new Vector2(0.5f, 2f), wallColor, "Ground", false);
            ExitDoor exitDoor = CreateTriggerZone("ExitDoor", new Vector2(25f, 0.6f), new Vector2(0.8f, 1.2f), new Color(0.2f, 1f, 0.4f, 0.4f)).AddComponent<ExitDoor>();

            CreateCheckpoint(new Vector2(2f, 0.5f));
        }

        private static void UnityEvent_AddPersistent(Object source, string eventFieldName, Object target, string methodName)
        {
            SerializedObject so = new SerializedObject(source);
            SerializedProperty eventProp = so.FindProperty(eventFieldName);

            var eventFieldInfo = source.GetType().GetField(eventFieldName,
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            if (eventFieldInfo == null)
                return;

            var unityEvent = eventFieldInfo.GetValue(source) as UnityEngine.Events.UnityEvent;
            if (unityEvent == null)
                return;

            var methodInfo = target.GetType().GetMethod(methodName, System.Type.EmptyTypes);
            if (methodInfo == null)
                return;

            var action = System.Delegate.CreateDelegate(typeof(UnityEngine.Events.UnityAction), target, methodInfo) as UnityEngine.Events.UnityAction;
            UnityEventTools.AddPersistentListener(unityEvent, action);
            EditorUtility.SetDirty(source);
        }

        private static void CreateCheckpoint(Vector2 pos)
        {
            CreateTriggerZone("CheckpointStart", pos, new Vector2(0.6f, 1.6f), new Color(0f, 1f, 0.4f, 0.15f))
                .AddComponent<CheckpointZone>();
        }

        private static Camera CreateCamera(Color backgroundColor)
        {
            GameObject camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            Camera cam = camGO.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.backgroundColor = backgroundColor;
            cam.transform.position = new Vector3(0f, 1f, -10f);
            camGO.AddComponent<AudioListener>();
            return cam;
        }

        private static void CreateGlobalVolume()
        {
            System.IO.Directory.CreateDirectory("Assets/Settings");

            GameObject volumeGO = new GameObject("GlobalVolume");
            Volume volume = volumeGO.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 0f;

            VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, "Assets/Settings/ShadowSwapVolumeProfile.asset");
            profile.Add<ColorAdjustments>(true);
            volume.sharedProfile = profile;

            volumeGO.AddComponent<ScreenOverlayController>();
        }

        private static void CreateEventSystem()
        {
            GameObject go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<StandaloneInputModule>();
        }

        private static GameObject CreateBootstrap()
        {
            GameObject root = new GameObject("Bootstrap");

            GameObject gmGO = new GameObject("GameManager");
            gmGO.transform.SetParent(root.transform);
            gmGO.AddComponent<GameManager>();

            GameObject amGO = new GameObject("AudioManager");
            amGO.transform.SetParent(root.transform);
            AudioManager audioManager = amGO.AddComponent<AudioManager>();
            AudioSource musicSource = amGO.AddComponent<AudioSource>();
            AudioSource sfxSource = amGO.AddComponent<AudioSource>();
            SetField(audioManager, "musicSource", musicSource);
            SetField(audioManager, "sfxSource", sfxSource);

            GameObject transitionCanvasGO = CreateFullscreenCanvas("TransitionCanvas", Color.black, 999);
            transitionCanvasGO.transform.SetParent(root.transform);
            CanvasGroup transitionGroup = transitionCanvasGO.GetComponent<CanvasGroup>();
            SceneTransitionController transitionController = transitionCanvasGO.AddComponent<SceneTransitionController>();
            SetField(transitionController, "fadeGroup", transitionGroup);

            GameObject loadingCanvasGO = CreateFullscreenCanvas("LoadingCanvas", new Color(0.02f, 0.02f, 0.03f), 998);
            loadingCanvasGO.transform.SetParent(root.transform);
            CanvasGroup loadingGroup = loadingCanvasGO.GetComponent<CanvasGroup>();
            LoadingScreenUI loadingUI = loadingCanvasGO.AddComponent<LoadingScreenUI>();
            SetField(loadingUI, "canvasGroup", loadingGroup);

            GameObject barBgGO = new GameObject("BarBackground", typeof(RectTransform));
            barBgGO.transform.SetParent(loadingCanvasGO.transform, false);
            RectTransform barBgRect = barBgGO.GetComponent<RectTransform>();
            barBgRect.sizeDelta = new Vector2(500f, 30f);
            barBgRect.anchoredPosition = Vector2.zero;
            Image barBg = barBgGO.AddComponent<Image>();
            barBg.color = new Color(1f, 1f, 1f, 0.15f);

            GameObject barFillGO = new GameObject("BarFill", typeof(RectTransform));
            barFillGO.transform.SetParent(barBgGO.transform, false);
            RectTransform barFillRect = barFillGO.GetComponent<RectTransform>();
            barFillRect.anchorMin = new Vector2(0f, 0f);
            barFillRect.anchorMax = new Vector2(1f, 1f);
            barFillRect.offsetMin = Vector2.zero;
            barFillRect.offsetMax = Vector2.zero;
            Image barFill = barFillGO.AddComponent<Image>();
            barFill.color = new Color(0.4f, 0.8f, 1f);
            barFill.type = Image.Type.Filled;
            barFill.fillMethod = Image.FillMethod.Horizontal;
            barFill.fillAmount = 0f;
            SetField(loadingUI, "progressFill", barFill);

            GameObject sceneLoaderGO = new GameObject("SceneLoader");
            sceneLoaderGO.transform.SetParent(root.transform);
            SceneLoader sceneLoader = sceneLoaderGO.AddComponent<SceneLoader>();
            SetField(sceneLoader, "loadingScreen", loadingUI);
            SetField(sceneLoader, "transition", transitionController);

            return root;
        }

        private static GameObject CreateFullscreenCanvas(string name, Color color, int sortOrder)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortOrder;
            CanvasScaler scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            go.AddComponent<GraphicRaycaster>();
            CanvasGroup group = go.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;

            GameObject bgGO = new GameObject("Background", typeof(RectTransform));
            bgGO.transform.SetParent(go.transform, false);
            RectTransform bgRect = bgGO.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            Image bgImage = bgGO.AddComponent<Image>();
            bgImage.color = color;

            return go;
        }

        private static GameObject CreateCanvas(string name)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            go.AddComponent<GraphicRaycaster>();
            return go;
        }

        private static Text CreateLabel(Transform parent, string name, string text, Vector2 anchoredPos, int fontSize, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(900f, 100f);
            rect.anchoredPosition = anchoredPos;
            Text label = go.AddComponent<Text>();
            label.text = text;
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = fontSize;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = color;
            return label;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 anchoredPos)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(280f, 64f);
            rect.anchoredPosition = anchoredPos;

            Image bg = go.AddComponent<Image>();
            bg.color = new Color(0.16f, 0.18f, 0.22f);

            Button button = go.AddComponent<Button>();
            go.AddComponent<ButtonHoverEffect>();

            CreateLabel(go.transform, "Label", label, Vector2.zero, 28, Color.white);

            return button;
        }

        private static void BuildAvatarUI(Transform parent)
        {
            GameObject avatarGO = new GameObject("CharacterAvatar", typeof(RectTransform));
            avatarGO.transform.SetParent(parent, false);
            RectTransform rect = avatarGO.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(24f, -24f);
            rect.sizeDelta = new Vector2(72f, 72f);

            Image avatarImage = avatarGO.AddComponent<Image>();
            avatarImage.sprite = GetSquareSprite(new Color(0.55f, 0.78f, 1f));

            CharacterAvatarUI avatarUI = avatarGO.AddComponent<CharacterAvatarUI>();
            SetField(avatarUI, "avatarImage", avatarImage);
            SetField(avatarUI, "physicalAvatarSprite", GetSquareSprite(new Color(0.55f, 0.78f, 1f)));
            SetField(avatarUI, "shadowAvatarSprite", GetSquareSprite(new Color(0.05f, 0.05f, 0.08f, 0.85f)));
            SetField(avatarUI, "pulseTarget", rect);
        }

        private static void BuildPauseMenu(Transform parent)
        {
            GameObject panel = new GameObject("PausePanel", typeof(RectTransform));
            panel.transform.SetParent(parent, false);
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bg = panel.AddComponent<Image>();
            bg.color = new Color(0f, 0f, 0f, 0.75f);

            PauseMenuUI pauseUI = panel.AddComponent<PauseMenuUI>();
            SetField(pauseUI, "pausePanel", panel);
            SetField(pauseUI, "mainMenuSceneName", "MainMenu");

            CreateLabel(panel.transform, "PausedLabel", "PAUSED", new Vector2(0f, 160f), 48, Color.white);

            Button resumeBtn = CreateButton(panel.transform, "ResumeButton", "RESUME", new Vector2(0f, 60f));
            UnityEventTools.AddPersistentListener(resumeBtn.onClick, pauseUI.OnResumePressed);

            Button restartBtn = CreateButton(panel.transform, "RestartButton", "RESTART", new Vector2(0f, -20f));
            UnityEventTools.AddPersistentListener(restartBtn.onClick, pauseUI.OnRestartPressed);

            Button quitBtn = CreateButton(panel.transform, "QuitToMenuButton", "QUIT TO MENU", new Vector2(0f, -100f));
            UnityEventTools.AddPersistentListener(quitBtn.onClick, pauseUI.OnQuitToMenuPressed);
        }

        private static PhysicalBodyController CreatePhysicalBody(Vector2 pos)
        {
            GameObject go = CreateBody("PhysicalBody", pos, new Color(0.45f, 0.78f, 1f), "PhysicalBody");
            PhysicalBodyController controller = go.AddComponent<PhysicalBodyController>();
            ConfigureMovement(go, controller);
            SetField(controller, "deadlyHazardLayer", (LayerMask)LayerMask.GetMask("Hazard"));
            SetField(controller, "alarmLayer", (LayerMask)LayerMask.GetMask("Alarm"));
            return controller;
        }

        private static ShadowBodyController CreateShadowBody(Vector2 pos)
        {
            GameObject go = CreateBody("ShadowBody", pos, new Color(0.05f, 0.05f, 0.08f), "ShadowBody");
            ShadowBodyController controller = go.AddComponent<ShadowBodyController>();
            ConfigureMovement(go, controller);
            return controller;
        }

        private static GameObject CreateBody(string name, Vector2 pos, Color color, string layerName)
        {
            GameObject go = new GameObject(name);
            go.transform.position = pos;
            go.tag = name;
            SetLayer(go, layerName);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetSquareSprite(color);
            go.transform.localScale = new Vector3(0.8f, 0.8f, 1f);

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 3f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1f, 1f);

            GameObject groundCheck = new GameObject("GroundCheck");
            groundCheck.transform.SetParent(go.transform, false);
            groundCheck.transform.localPosition = new Vector3(0f, -0.55f, 0f);

            return go;
        }

        private static void ConfigureMovement(GameObject go, PlayerMovement2D controller)
        {
            SetField(controller, "groundCheck", go.transform.Find("GroundCheck"));
            SetField(controller, "groundCheckRadius", 0.15f);
            SetField(controller, "groundLayer", (LayerMask)LayerMask.GetMask("Ground"));
            SetField(controller, "moveSpeed", 4.5f);
            SetField(controller, "jumpForce", 9f);
        }

        private static GameObject CreateSolid(string name, Vector2 pos, Vector2 size, Color color, string layerName, bool isTrigger)
        {
            GameObject go = new GameObject(name);
            go.transform.position = pos;
            SetLayer(go, layerName);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetSquareSprite(color);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = isTrigger;

            return go;
        }

        private static GameObject CreateTriggerZone(string name, Vector2 pos, Vector2 size, Color color)
        {
            return CreateSolid(name, pos, size, color, "Default", true);
        }

        private static void SetLayer(GameObject go, string layerName)
        {
            int layer = LayerMask.NameToLayer(layerName);
            if (layer >= 0)
                go.layer = layer;
        }

        private static Sprite GetSquareSprite(Color color)
        {
            string key = ColorUtility.ToHtmlStringRGBA(color);
            if (SquareCache.TryGetValue(key, out Sprite existing) && existing != null)
                return existing;

            Sprite sprite = SpriteFactory.CreateSquare("sq_" + key, color);
            SquareCache[key] = sprite;
            return sprite;
        }

        private static void SetField(object target, string fieldName, object value)
        {
            var fieldInfo = target.GetType().GetField(fieldName,
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            if (fieldInfo == null)
            {
                Debug.LogWarning($"Field '{fieldName}' tidak ditemukan pada {target.GetType().Name}");
                return;
            }

            fieldInfo.SetValue(target, value);

            if (target is Object unityObject)
                EditorUtility.SetDirty(unityObject);
        }
    }
}

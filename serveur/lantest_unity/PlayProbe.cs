using System;
using System.IO;
using System.Reflection;
using System.Threading;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using TMPro;

// Sonde batch/GUI : ouvre une scene, entre en Play sans domain reload,
// laisse tourner quelques secondes, capture une image puis quitte.
public static class PlayProbe
{
    private static readonly string StateFile = @"E:\BattleAces_playprobe_state.txt";
    private static Timer _timer;
    private static bool _entered;
    private static bool _exitRequested;
    private static DateTime _startedAt;
    private static DateTime _enteredAt;
    private static bool _screenshotDone;
    private static bool _visualPrepared;
    private static bool _fallbackDone;
    private static bool _bootStarted;
    private static bool _bootDumped;
    private static bool _uiBooted;
    private static bool _uiDumped;
    private static bool _lanStarted;
    private static string _screenshotPath;

    public static void Run()
    {
        string scene = Environment.GetEnvironmentVariable("PLAYPROBE_SCENE");
        if (string.IsNullOrEmpty(scene))
        {
            scene = "Assets/RGame/Scenes/System/RGameInit.unity";
        }
        _screenshotPath = Environment.GetEnvironmentVariable("PLAYPROBE_SCREENSHOT");
        _startedAt = DateTime.UtcNow;
        File.WriteAllText(StateFile, "run " + DateTime.Now.ToString("O") +
            " scene=" + scene + Environment.NewLine);
        Debug.Log("PLAYPROBE run scene=" + scene);

        EditorSettings.enterPlayModeOptionsEnabled = true;
        EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;
        EditorApplication.update += OnEditorUpdate;
        EnsureGameView();

        try
        {
            EditorSceneManager.OpenScene(scene, OpenSceneMode.Single);
            Debug.Log("PLAYPROBE scene opened");
        }
        catch (Exception ex)
        {
            Append("open failed " + ex);
            Debug.LogException(ex);
            ExitNow("open-failed");
            return;
        }

        EditorApplication.playModeStateChanged += OnPlayMode;
        _timer = new Timer(_ => ExitNow("fallback-timeout"), null, 180000, Timeout.Infinite);
        EditorApplication.isPlaying = true;
        Debug.Log("PLAYPROBE play requested");
    }

    private static void OnPlayMode(PlayModeStateChange change)
    {
        Append("playmode " + change);
        if (change != PlayModeStateChange.EnteredPlayMode || _entered)
        {
            return;
        }
        _entered = true;
        _enteredAt = DateTime.UtcNow;
        Debug.Log("PLAYPROBE entered play");
    }

    private static void EnsureGameView()
    {
        try
        {
            Type gameViewType = Type.GetType("UnityEditor.GameView,UnityEditor");
            if (gameViewType != null)
            {
                EditorWindow window = EditorWindow.GetWindow(gameViewType);
                window.Show();
                window.Focus();
                Debug.Log("PLAYPROBE GameView opened");
            }
        }
        catch (Exception ex)
        {
            Append("gameview failed " + ex.Message);
        }
    }

    private static void OnEditorUpdate()
    {
        int shotAt = GetEnvInt("PLAYPROBE_SHOT_AT", 8);
        int duration = GetEnvInt("PLAYPROBE_DURATION", 30);
        // En batchmode, la fenetre GameView peut ne pas exister : on continue
        // quand meme pour laisser les Awake/Start s'executer.
        if (_entered && !_visualPrepared && (DateTime.UtcNow - _enteredAt).TotalSeconds >= 2)
        {
            _visualPrepared = true;
            PrepareVisualProbe();
        }

        if (_entered && !_lanStarted &&
            Environment.GetEnvironmentVariable("PLAYPROBE_LAN") == "1" &&
            (DateTime.UtcNow - _enteredAt).TotalSeconds >= 4)
        {
            _lanStarted = true;
            SpawnLanClient();
        }

        string bootMode = Environment.GetEnvironmentVariable("PLAYPROBE_BOOT");
        if (_entered && !_bootStarted && !string.IsNullOrEmpty(bootMode) &&
            (DateTime.UtcNow - _enteredAt).TotalSeconds >= 3)
        {
            _bootStarted = true;
            BootManagers(bootMode);
        }
        if (_bootStarted && !_bootDumped && (DateTime.UtcNow - _enteredAt).TotalSeconds >= 7)
        {
            _bootDumped = true;
            DumpLoadedScenes();
        }
        if (_bootStarted && !_uiBooted && (DateTime.UtcNow - _enteredAt).TotalSeconds >= 8)
        {
            _uiBooted = true;
            BootMenuUi();
        }
        if (_uiBooted && !_uiDumped && (DateTime.UtcNow - _enteredAt).TotalSeconds >= 11)
        {
            _uiDumped = true;
            DumpUiState();
        }

        if (_entered && !_screenshotDone && !string.IsNullOrEmpty(_screenshotPath) &&
            (DateTime.UtcNow - _enteredAt).TotalSeconds >= shotAt)
        {
            _screenshotDone = true;
            try
            {
                ScreenCapture.CaptureScreenshot(_screenshotPath);
                Append("screenshot " + _screenshotPath);
                Debug.Log("PLAYPROBE screenshot " + _screenshotPath);
            }
            catch (Exception ex)
            {
                Append("screenshot failed " + ex.Message);
            }
        }

        if (_screenshotDone && !_fallbackDone && !string.IsNullOrEmpty(_screenshotPath) &&
            (DateTime.UtcNow - _enteredAt).TotalSeconds >= shotAt + 6)
        {
            _fallbackDone = true;
            CaptureCameraFallback(_screenshotPath + ".camera.png");
        }

        double elapsed = (DateTime.UtcNow - _startedAt).TotalSeconds;
        if (duration > 0 && _entered && elapsed >= duration)
        {
            ExitNow("entered-timeout");
        }
        if (!_entered && elapsed >= 90)
        {
            ExitNow("never-entered-timeout");
        }
    }

    private static void SpawnLanClient()
    {
        try
        {
            var go = new GameObject("LanTestClient");
            UnityEngine.Object.DontDestroyOnLoad(go);
            LanTestClient client = go.AddComponent<LanTestClient>();
            client.host = GetEnvString("PLAYPROBE_HOST", "127.0.0.1");
            client.port = GetEnvString("PLAYPROBE_PORT", "10148");
            client.playerName = GetEnvString("PLAYPROBE_NAME", "EditorPlayer");
            client.steamId = GetEnvString("PLAYPROBE_STEAM", "1111");
            client.deckUnits = GetEnvString("PLAYPROBE_DECK", "74,75");
            client.twoVTwo = GetEnvString("PLAYPROBE_MODE", "1v1") == "2v2";
            client.autoConnect = GetEnvString("PLAYPROBE_LAN_AUTOCONNECT", "1") == "1";
            client.autoSequence = GetEnvString("PLAYPROBE_LAN_SEQUENCE", "0") == "1";
            client.autoStart = GetEnvString("PLAYPROBE_LAN_START", "0") == "1";
            client.showPanel = true;
            client.drawBackground = true;
            Append("lan client spawned host=" + client.host + ":" + client.port +
                " name=" + client.playerName + " steam=" + client.steamId +
                " mode=" + (client.twoVTwo ? "2v2" : "1v1") +
                " autoconnect=" + client.autoConnect +
                " sequence=" + client.autoSequence + " start=" + client.autoStart);

            if (GetEnvString("PLAYPROBE_LAN_SECOND", "0") == "1")
            {
                var go2 = new GameObject("LanTestClient2");
                UnityEngine.Object.DontDestroyOnLoad(go2);
                LanTestClient second = go2.AddComponent<LanTestClient>();
                second.host = client.host;
                second.port = client.port;
                second.playerName = GetEnvString("PLAYPROBE_NAME2", "EditorTwo");
                second.steamId = GetEnvString("PLAYPROBE_STEAM2", "2222");
                second.deckUnits = GetEnvString("PLAYPROBE_DECK2", "76,77");
                second.twoVTwo = client.twoVTwo;
                second.autoConnect = true;
                second.autoSequence = true;
                second.autoStart = false;
                second.autoDelay = 2f;
                second.showPanel = false;
                second.drawBackground = false;
                Append("lan second client spawned name=" + second.playerName +
                    " steam=" + second.steamId);
            }
        }
        catch (Exception ex)
        {
            Append("lan client spawn failed " + ex.GetType().Name + ": " + ex.Message);
        }
    }

    private static string GetEnvString(string name, string fallback)
    {
        string value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrEmpty(value) ? fallback : value;
    }

    private static void BootManagers(string mode)
    {
        try
        {
            Append("boot mode=" + mode);
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.LoadSceneInPlayMode(
                "Assets/RGameManagers.unity",
                new UnityEngine.SceneManagement.LoadSceneParameters(
                    UnityEngine.SceneManagement.LoadSceneMode.Additive));
            Append("boot managers scene=" + scene.name + " loaded=" + scene.isLoaded);
        }
        catch (Exception ex)
        {
            Append("boot failed " + ex.GetType().Name + ": " + ex.Message);
        }
    }

    private static void DumpLoadedScenes()
    {
        for (int i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCount; i++)
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);
            Append("loaded scene " + scene.name + " path=" + scene.path + " loaded=" + scene.isLoaded);
            if (!scene.isLoaded) continue;
            foreach (var root in scene.GetRootGameObjects())
            {
                var parts = new System.Collections.Generic.List<string>();
                foreach (var component in root.GetComponents<Component>())
                {
                    if (component != null) parts.Add(component.GetType().FullName);
                }
                Append("loaded root " + scene.name + "/" + root.name +
                    " active=" + root.activeSelf + ": " + string.Join(", ", parts));
                if (root.name == "UIMenuCanvas")
                {
                    Append("UIMenuCanvas children=" + root.transform.childCount);
                    foreach (Transform child in root.transform)
                    {
                        Append("UIMenuCanvas child " + child.name + " active=" + child.gameObject.activeSelf +
                            " graphics=" + child.GetComponentsInChildren<Graphic>(true).Length);
                    }
                }
            }
        }
    }

    private static void BootMenuUi()
    {
        try
        {
            Uncapped.RGameSingleton singleton =
                UnityEngine.Object.FindObjectOfType<Uncapped.RGameSingleton>();
            if (singleton == null)
            {
                Append("ui boot: RGameSingleton not found");
                return;
            }
            Type baseType = typeof(Uncapped.RGameSingleton).BaseType;
            FieldInfo instanceField = baseType == null ? null :
                baseType.GetField("_instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            if (instanceField == null)
            {
                Append("ui boot: singleton _instance field not found on " +
                    (baseType == null ? "null" : baseType.FullName));
            }
            else
            {
                instanceField.SetValue(null, singleton);
                Append("ui boot: singleton instance set");
            }
            Append("ui boot: singleton UI pool=" +
                (singleton.UIPoolManagerList == null ? "null" : singleton.UIPoolManagerList.name));

            Uncapped.UI.UIPoolManager pool = singleton.UIPoolManagerList;
            if (pool == null)
            {
                var pools = Resources.FindObjectsOfTypeAll<Uncapped.UI.UIPoolManager>();
                if (pools.Length > 0) pool = pools[0];
            }
            if (pool != null)
            {
                try
                {
                    pool.Init(singleton, singleton);
                    Append("ui boot: pool initialized " + pool.name);
                }
                catch (Exception ex)
                {
                    Append("ui boot: pool init failed " + Describe(ex));
                }
            }
            else
            {
                Append("ui boot: no UIPoolManager asset");
            }

            Uncapped.UI.UIMenuController[] menus =
                Resources.FindObjectsOfTypeAll<Uncapped.UI.UIMenuController>();
            Uncapped.UI.UIMenuController menu = null;
            foreach (var candidate in menus)
            {
                if (candidate != null && candidate.gameObject != null &&
                    candidate.gameObject.scene.IsValid())
                {
                    menu = candidate;
                    break;
                }
            }
            Append("ui boot: menu candidates=" + menus.Length +
                " selected=" + (menu == null ? "none" : menu.gameObject.name));
            if (menu == null) return;

            SetPrivate(menu, "_menuDependencies", singleton);
            SetPrivate(menu, "_gameDependencies", singleton);
            SetPrivate(menu, "_pool", pool);
            try { SetPrivate(menu, "_signalRouter", singleton.SignalRouter); }
            catch (Exception ex) { Append("ui boot: signal router unavailable " + Describe(ex)); }
            try { SetPrivate(menu, "_menuSceneManager", singleton.MenuSceneManager); }
            catch (Exception ex) { Append("ui boot: menu scene manager unavailable " + Describe(ex)); }
            try { SetPrivate(menu, "_navigationStack", singleton.NavigationStack); }
            catch (Exception ex) { Append("ui boot: navigation stack unavailable " + Describe(ex)); }
            try { SetPrivate(menu, "_menuFlowGraph", GetPrivate(singleton, "_menuFlowController")); }
            catch (Exception ex) { Append("ui boot: menu flow unavailable " + Describe(ex)); }
            try { SetPrivate(menu, "_featureToggles", singleton.FeatureToggles); }
            catch (Exception ex) { Append("ui boot: feature toggles unavailable " + Describe(ex)); }

            object show = GetPrivate(menu, "_showMainMenu");
            Append("ui boot: showMainMenu=" + (show == null ? "null" : show.GetType().FullName));
            if (show != null && pool != null && pool.GetType() != null)
            {
                try
                {
                    MethodInfo showMethod = show.GetType().GetMethod("Show",
                        BindingFlags.Instance | BindingFlags.Public,
                        null, new[] { typeof(Uncapped.UI.IUIObjectPool) }, null);
                    if (showMethod == null)
                    {
                        Append("ui boot: Show(IUIObjectPool) not found");
                    }
                    else
                    {
                        object uiObject = showMethod.Invoke(show, new object[] { pool });
                        Append("ui boot: Show result=" +
                            (uiObject == null ? "null" : uiObject.GetType().Name));
                    }
                }
                catch (Exception ex)
                {
                    Append("ui boot: direct Show failed " + Describe(ex));
                }
            }

            try
            {
                menu.Initialize();
                Append("ui boot: UIMenuController.Initialize called");
            }
            catch (Exception ex)
            {
                Append("ui boot: Initialize failed " + Describe(ex));
            }
        }
        catch (Exception ex)
        {
            Append("ui boot failed " + Describe(ex));
        }
    }

    private static void DumpUiState()
    {
        try
        {
            var canvases = Resources.FindObjectsOfTypeAll<Canvas>();
            foreach (var canvas in canvases)
            {
                if (canvas == null || canvas.gameObject == null ||
                    !canvas.gameObject.scene.IsValid()) continue;
                if (canvas.gameObject.name == "UIMenuCanvas" ||
                    canvas.gameObject.name == "UIPopupCanvas" ||
                    canvas.gameObject.name == "UIDialogCanvasLayer")
                {
                    Append("ui dump " + canvas.gameObject.name +
                        " active=" + canvas.gameObject.activeInHierarchy +
                        " children=" + canvas.transform.childCount +
                        " graphics=" + canvas.GetComponentsInChildren<Graphic>(true).Length);
                    int n = 0;
                    foreach (Transform child in canvas.transform)
                    {
                        Append("ui dump child " + child.name +
                            " active=" + child.gameObject.activeSelf +
                            " graphics=" + child.GetComponentsInChildren<Graphic>(true).Length);
                        if (++n >= 15) break;
                    }
                }
            }
            foreach (var menu in Resources.FindObjectsOfTypeAll<Uncapped.UI.UIMenuController>())
            {
                if (menu == null || menu.gameObject == null || !menu.gameObject.scene.IsValid()) continue;
                Append("ui dump menu=" + menu.gameObject.name +
                    " root=" + (menu.transform as RectTransform != null) +
                    " graphics=" + menu.GetComponentsInChildren<Graphic>(true).Length);
            }
        }
        catch (Exception ex)
        {
            Append("ui dump failed " + Describe(ex));
        }
    }

    private static void SetPrivate(object target, string name, object value)
    {
        if (target == null) return;
        Type type = target.GetType();
        while (type != null)
        {
            FieldInfo field = type.GetField(name,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (field != null)
            {
                field.SetValue(target, value);
                return;
            }
            type = type.BaseType;
        }
    }

    private static object GetPrivate(object target, string name)
    {
        if (target == null) return null;
        Type type = target.GetType();
        while (type != null)
        {
            FieldInfo field = type.GetField(name,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (field != null) return field.GetValue(target);
            type = type.BaseType;
        }
        return null;
    }

    private static string Describe(Exception ex)
    {
        while (ex is TargetInvocationException && ex.InnerException != null) ex = ex.InnerException;
        return ex.GetType().Name + ": " + ex.Message;
    }

    private static int GetEnvInt(string name, int fallback)
    {
        string value = Environment.GetEnvironmentVariable(name);
        return int.TryParse(value, out int parsed) ? parsed : fallback;
    }

    private static void PrepareVisualProbe()
    {
        try
        {
            foreach (Camera camera in Resources.FindObjectsOfTypeAll<Camera>())
            {
                if (camera == null || camera.gameObject == null ||
                    !camera.gameObject.scene.IsValid())
                {
                    continue;
                }
                Append("camera " + camera.gameObject.name + " active=" +
                    camera.gameObject.activeInHierarchy + " enabled=" + camera.enabled +
                    " target=" + (camera.targetTexture != null) +
                    " mask=" + camera.cullingMask + " depth=" + camera.depth);
                if (camera.gameObject.name == "Hangar Camera")
                {
                    camera.gameObject.SetActive(true);
                    camera.enabled = true;
                    camera.targetTexture = null;
                    camera.cullingMask = ~0;
                    camera.clearFlags = CameraClearFlags.SolidColor;
                    camera.backgroundColor = new Color(0.04f, 0.08f, 0.16f, 1f);
                    camera.depth = 100;
                    Append("Hangar Camera activated");
                }
            }

            foreach (Canvas canvas in Resources.FindObjectsOfTypeAll<Canvas>())
            {
                if (canvas == null || canvas.gameObject == null ||
                    !canvas.gameObject.scene.IsValid())
                {
                    continue;
                }
                Append("canvas " + canvas.gameObject.name +
                    " activeHierarchy=" + canvas.gameObject.activeInHierarchy +
                    " enabled=" + canvas.enabled +
                    " mode=" + canvas.renderMode +
                    " worldCamera=" + (canvas.worldCamera == null ? "none" : canvas.worldCamera.name) +
                    " sorting=" + canvas.sortingOrder +
                    " childCount=" + canvas.transform.childCount);
            }

            int activeGraphics = 0;
            int inactiveGraphics = 0;
            foreach (Graphic graphic in Resources.FindObjectsOfTypeAll<Graphic>())
            {
                if (graphic == null || graphic.gameObject == null ||
                    !graphic.gameObject.scene.IsValid())
                {
                    continue;
                }
                if (graphic.isActiveAndEnabled && graphic.color.a > 0.01f)
                {
                    activeGraphics++;
                }
                else
                {
                    inactiveGraphics++;
                }
            }
            Append("graphics active=" + activeGraphics + " inactive=" + inactiveGraphics);

            foreach (var root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
            {
                Append("root " + root.name + " active=" + root.activeSelf);
                var parts = new System.Collections.Generic.List<string>();
                foreach (var component in root.GetComponents<Component>())
                {
                    if (component != null) parts.Add(component.GetType().FullName);
                }
                Append("components " + root.name + ": " + string.Join(", ", parts));
            }

            string uiPrefab = Environment.GetEnvironmentVariable("PLAYPROBE_UI");
            if (!string.IsNullOrEmpty(uiPrefab))
            {
                SpawnUiProbe(uiPrefab);
            }
        }
        catch (Exception ex)
        {
            Append("visual probe failed " + ex.Message);
        }
    }
    private static void SpawnUiProbe(string assetPath)
    {
        try
        {
            RenderPipelineAsset before = GraphicsSettings.currentRenderPipeline;
            Append("pipeline before=" + (before == null ? "none" : before.GetType().FullName) +
                " quality=" + (QualitySettings.renderPipeline == null ? "none" : QualitySettings.renderPipeline.GetType().FullName));
            if (Environment.GetEnvironmentVariable("PLAYPROBE_BUILTIN") == "1")
            {
                GraphicsSettings.defaultRenderPipeline = null;
                QualitySettings.renderPipeline = null;
                Append("pipeline cleared=" + (GraphicsSettings.currentRenderPipeline == null));
            }
            Shader uiShader = Shader.Find("UI/Default");
            Append("ui shader=" + (uiShader == null ? "missing" : uiShader.name + " supported=" + uiShader.isSupported));

            var canvasGo = new GameObject("UiProbeCanvas",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 5000;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.transform.position = Vector3.zero;
            canvasGo.transform.localScale = Vector3.one;

            var testGo = new GameObject("UiProbeTest", typeof(RawImage));
            testGo.transform.SetParent(canvasGo.transform, false);
            var testRect = testGo.GetComponent<RectTransform>();
            testRect.anchorMin = Vector2.zero;
            testRect.anchorMax = Vector2.one;
            testRect.offsetMin = Vector2.zero;
            testRect.offsetMax = Vector2.zero;
            var texture = new Texture2D(8, 8, TextureFormat.RGBA32, false);
            Color[] colors = new Color[64];
            for (int i = 0; i < colors.Length; i++)
            {
                colors[i] = Color.red;
            }
            texture.SetPixels(colors);
            texture.Apply();
            RawImage test = testGo.GetComponent<RawImage>();
            test.texture = texture;
            test.color = Color.red;
            test.raycastTarget = false;
            testGo.SetActive(assetPath == "TEST");
            CanvasRenderer testCr = test.GetComponent<CanvasRenderer>();
            if (testCr == null)
            {
                testCr = testGo.AddComponent<CanvasRenderer>();
                Append("test renderer ajoute");
            }
            testCr.cull = false;
            testCr.SetAlpha(1f);
            Append("test material=" + (test.material == null ? "null" : test.material.shader.name +
                " supported=" + test.material.shader.isSupported) +
                " rendererCull=" + testCr.cull +
                " active=" + test.isActiveAndEnabled);
            Append("test overlay canvas root=" + canvas.isRootCanvas +
                " rect=" + testRect.rect + " layer=" + canvasGo.layer +
                " scale=" + canvas.scaleFactor + " display=" + canvas.targetDisplay +
                " pixelRect=" + canvas.pixelRect + " renderSize=" + canvas.renderingDisplaySize +
                " sorting=" + canvas.sortingOrder + " active=" + test.isActiveAndEnabled);
            if (assetPath == "TEST")
            {
                Append("test overlay only");
                return;
            }

            GameObject prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (prefab == null)
            {
                Append("ui prefab introuvable " + assetPath);
                return;
            }

            GameObject instance = UnityEngine.Object.Instantiate(prefab, canvasGo.transform, false);
            instance.name = prefab.name + "_Probe";
            instance.SetActive(true);
            foreach (MonoBehaviour behaviour in instance.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (behaviour == null)
                {
                    continue;
                }
                string ns = behaviour.GetType().Namespace ?? string.Empty;
                if (ns.StartsWith("Doozy", StringComparison.Ordinal) ||
                    ns.StartsWith("Uncapped", StringComparison.Ordinal) ||
                    ns.StartsWith("RGame", StringComparison.Ordinal) ||
                    ns.StartsWith("Plugins", StringComparison.Ordinal) ||
                    ns.StartsWith("Febucci", StringComparison.Ordinal) ||
                    ns.StartsWith("Flexalon", StringComparison.Ordinal) ||
                    ns.StartsWith("Sirenix", StringComparison.Ordinal) ||
                    ns.StartsWith("Hextant", StringComparison.Ordinal))
                {
                    behaviour.enabled = false;
                }
            }
            TMP_FontAsset probeFont = UnityEditor.AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/Resources/fonts & materials/NotoSans-Medium-GlobalSettings SDF.asset");
            if (probeFont != null)
            {
                Material fontMaterial = probeFont.material;
                Append("tmp font material=" + (fontMaterial == null ? "null" :
                    fontMaterial.shader.name + " supported=" + fontMaterial.shader.isSupported +
                    " face=" + (fontMaterial.HasProperty("_FaceColor") ? fontMaterial.GetColor("_FaceColor").ToString() : "n/a")));
            }
            Material uiTextMaterial = new Material(Shader.Find("UI/Default"));
            if (probeFont != null && probeFont.material != null)
            {
                uiTextMaterial.mainTexture = probeFont.material.mainTexture;
            }
            uiTextMaterial.color = Color.white;
            Append("tmp fallback material=" + uiTextMaterial.shader.name +
                " texture=" + (uiTextMaterial.mainTexture == null ? "null" : uiTextMaterial.mainTexture.name));
            int tmpCount = 0;
            foreach (TMP_Text text in instance.GetComponentsInChildren<TMP_Text>(true))
            {
                if (probeFont != null)
                {
                    text.font = probeFont;
                    text.fontSharedMaterial = uiTextMaterial;
                }
                text.color = Color.white;
                text.ForceMeshUpdate();
                tmpCount++;
            }
            Append("tmp count=" + tmpCount + " font=" + (probeFont == null ? "null" : probeFont.name));

            foreach (Transform child in instance.GetComponentsInChildren<Transform>(true))
            {
                child.gameObject.SetActive(true);
            }
            var rect = instance.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                rect.localScale = Vector3.one;
                rect.localRotation = Quaternion.identity;
            }
            foreach (CanvasGroup group in instance.GetComponentsInChildren<CanvasGroup>(true))
            {
                group.alpha = 1f;
                group.interactable = true;
                group.blocksRaycasts = true;
            }
            int activeGraphics = 0;
            foreach (Graphic graphic in instance.GetComponentsInChildren<Graphic>(true))
            {
                graphic.enabled = true;
                Color color = graphic.color;
                color.a = 1f;
                graphic.color = color;
                CanvasRenderer graphicRenderer = graphic.GetComponent<CanvasRenderer>();
                if (graphicRenderer == null)
                {
                    graphicRenderer = graphic.gameObject.AddComponent<CanvasRenderer>();
                }
                graphicRenderer.cull = false;
                graphicRenderer.SetAlpha(1f);
                if (graphic.isActiveAndEnabled)
                {
                    activeGraphics++;
                }
            }
            int fadeCount = 0;
            foreach (Graphic graphic in instance.GetComponentsInChildren<Graphic>(true))
            {
                if (graphic == null) continue;
                RectTransform graphicRect = graphic.transform as RectTransform;
                if (graphicRect == null) continue;
                Vector2 size = graphicRect.rect.size;
                Color color = graphic.color;
                bool isFade =
                    graphic.gameObject == instance ||
                    graphic.gameObject.name == "BlackFade" ||
                    graphic.gameObject.name == "Vignette";
                if (isFade && size.x >= 1000f && size.y >= 500f &&
                    color.a > 0.5f && color.r < 0.08f && color.g < 0.08f && color.b < 0.08f)
                {
                    graphic.enabled = false;
                    fadeCount++;
                }
            }
            Append("ui fades disabled=" + fadeCount);
            Canvas.ForceUpdateCanvases();
            Append("ui instancie " + assetPath + " objects=" +
                instance.GetComponentsInChildren<Transform>(true).Length +
                " graphics=" + instance.GetComponentsInChildren<Graphic>(true).Length +
                " activeGraphics=" + activeGraphics +
                " canvas=" + canvasGo.name);
            DumpProbeHierarchy(instance, canvasGo.GetComponent<Canvas>());
        }
        catch (Exception ex)
        {
            Append("ui probe failed " + ex);
        }
    }
    private static void DumpProbeHierarchy(GameObject instance, Canvas parentCanvas)
    {
        try
        {
            Append("probe hierarchy root=" + instance.name + " parentCanvas=" + parentCanvas.name);
            foreach (Canvas canvas in instance.GetComponentsInChildren<Canvas>(true))
            {
                RectTransform rect = canvas.transform as RectTransform;
                CanvasGroup group = canvas.GetComponent<CanvasGroup>();
                Append("probe canvas " + canvas.gameObject.name +
                    " active=" + canvas.gameObject.activeInHierarchy +
                    " sorting=" + canvas.sortingOrder +
                    " override=" + canvas.overrideSorting +
                    " renderMode=" + canvas.renderMode +
                    " children=" + canvas.transform.childCount +
                    " graphics=" + canvas.GetComponentsInChildren<Graphic>(true).Length +
                    " group=" + (group == null ? "none" : group.alpha.ToString("0.00")) +
                    " rect=" + (rect == null ? "none" : rect.rect.ToString()));
            }
            int top = 0;
            foreach (Transform child in instance.transform)
            {
                AppendProbeNode(child, 0);
                if (++top >= 30) break;
            }
            int fullscreenBlack = 0;
            foreach (Graphic graphic in instance.GetComponentsInChildren<Graphic>(true))
            {
                if (graphic == null) continue;
                RectTransform rect = graphic.transform as RectTransform;
                if (rect == null) continue;
                Color color = graphic.color;
                if (color.a > 0.5f && color.r < 0.08f && color.g < 0.08f && color.b < 0.08f)
                {
                    Vector2 size = rect.rect.size;
                    if (size.x >= 1000f && size.y >= 500f)
                    {
                        if (fullscreenBlack < 20)
                        {
                            Append("probe black graphic " + GraphicPath(graphic.transform) +
                                " type=" + graphic.GetType().Name +
                                " color=" + color + " size=" + size +
                                " active=" + graphic.gameObject.activeInHierarchy +
                                " enabled=" + graphic.enabled);
                        }
                        fullscreenBlack++;
                    }
                }
            }
            Append("probe fullscreen black graphics=" + fullscreenBlack);
        }
        catch (Exception ex)
        {
            Append("probe hierarchy failed " + ex.Message);
        }
    }

    private static void AppendProbeNode(Transform node, int depth)
    {
        if (node == null || depth > 2) return;
        Graphic graphic = node.GetComponent<Graphic>();
        CanvasGroup group = node.GetComponent<CanvasGroup>();
        Canvas canvas = node.GetComponent<Canvas>();
        RectTransform rect = node as RectTransform;
        Append("node " + new string(' ', depth * 2) + node.name +
            " active=" + node.gameObject.activeSelf +
            " graphic=" + (graphic == null ? "none" : graphic.GetType().Name + " " + graphic.color) +
            " group=" + (group == null ? "none" : group.alpha.ToString("0.00")) +
            " canvas=" + (canvas == null ? "none" : canvas.sortingOrder.ToString()) +
            " rect=" + (rect == null ? "none" : rect.rect.ToString()));
        int n = 0;
        foreach (Transform child in node)
        {
            AppendProbeNode(child, depth + 1);
            if (++n >= 12) break;
        }
    }

    private static string GraphicPath(Transform transform)
    {
        string path = transform.name;
        Transform current = transform.parent;
        for (int i = 0; i < 4 && current != null; i++)
        {
            path = current.name + "/" + path;
            current = current.parent;
        }
        return path;
    }

    private static void CaptureCameraFallback(string path)
    {
        try
        {
            Camera best = null;
            foreach (Camera camera in Camera.allCameras)
            {
                if (!camera.isActiveAndEnabled || camera.targetTexture != null)
                {
                    continue;
                }
                if (best == null || camera.depth > best.depth)
                {
                    best = camera;
                }
            }
            if (best == null)
            {
                Append("camera fallback: no camera");
                return;
            }

            const int width = 1600;
            const int height = 900;
            RenderTexture rt = RenderTexture.GetTemporary(
                width, height, 24, RenderTextureFormat.ARGB32);
            RenderTexture previous = RenderTexture.active;
            best.targetTexture = rt;
            best.Render();
            RenderTexture.active = rt;
            var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            best.targetTexture = null;
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(rt);
            UnityEngine.Object.Destroy(texture);
            Append("camera fallback " + path);
        }
        catch (Exception ex)
        {
            Append("camera fallback failed " + ex.Message);
        }
    }

    private static void ExitNow(string why)
    {
        if (_exitRequested)
        {
            return;
        }
        _exitRequested = true;
        Append("exit " + why + " " + DateTime.Now.ToString("O"));
        try
        {
            if (EditorApplication.isPlaying)
            {
                EditorApplication.isPlaying = false;
            }
        }
        catch { }
        try { EditorApplication.Exit(0); } catch { }
    }

    private static void Append(string text)
    {
        try { File.AppendAllText(StateFile, text + Environment.NewLine); } catch { }
        Debug.Log("PLAYPROBE " + text);
    }
}

using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Builds the 03_Lifecycle exercise in one click: Tools → Break and Fix → Create 03_Lifecycle scene.
// The scene is made by code into Assets/Generated (never committed), so git pull stays clean.
public static class LifecycleSceneBuilder
{
    const string GeneratedFolder = "Assets/Generated";
    const string ScenePath = GeneratedFolder + "/03_Lifecycle.unity";

    static readonly Color32 Background = new Color32(24, 34, 58, 255);
    static readonly Color32 Green = new Color32(58, 170, 92, 255);
    static readonly Color32 Grey = new Color32(80, 90, 110, 255);
    static readonly Color32 Gold = new Color32(255, 205, 50, 255);

    [MenuItem("Tools/Break and Fix/Create 03_Lifecycle scene")]
    static void Create()
    {
        if (File.Exists(ScenePath))
        {
            // 0 = Open it, 1 = Cancel (also Esc or closing the window), 2 = Build again.
            int choice = EditorUtility.DisplayDialogComplex("03_Lifecycle",
                "The scene already exists. Open it, or build it again from scratch?\n\nBuilding again resets your changes to the scene.",
                "Open it", "Cancel", "Build again");
            if (choice == 1)
                return;
            if (choice == 0)
            {
                if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                    EditorSceneManager.OpenScene(ScenePath);
                return;
            }
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        if (!AssetDatabase.IsValidFolder(GeneratedFolder))
            AssetDatabase.CreateFolder("Assets", "Generated");

        BuildScene();
    }

    static void BuildScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var cameraGo = new GameObject("Main Camera");
        cameraGo.tag = "MainCamera";
        cameraGo.transform.position = new Vector3(0f, 0f, -10f);
        var camera = cameraGo.AddComponent<Camera>();
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Background;

        var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        eventSystem.transform.SetAsLastSibling();

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Canvas canvas = MakeCanvas("Canvas");

        // A safe-area-sized column: everything sits inside it.
        var game = new GameObject("Game", typeof(RectTransform));
        game.transform.SetParent(canvas.transform, false);
        Stretch((RectTransform)game.transform, 40f, 120f);

        Text coinText = MakeText("Coin Counter", game.transform, font, 72, TextAnchor.MiddleCenter, Gold);
        Place(coinText.rectTransform, new Vector2(0.27f, 1f), new Vector2(0f, -10f), new Vector2(800f, 100f));
        coinText.text = "Coins: 0";

        Text timerText = MakeText("Round Timer", game.transform, font, 52, TextAnchor.MiddleCenter, Color.white);
        Place(timerText.rectTransform, new Vector2(0.27f, 1f), new Vector2(0f, -110f), new Vector2(800f, 70f));
        timerText.text = "Time left: 30 s";

        Text toast = MakeText("Welcome Back Toast", game.transform, font, 50, TextAnchor.MiddleCenter, Gold);
        Place(toast.rectTransform, new Vector2(0.27f, 1f), new Vector2(0f, -185f), new Vector2(800f, 70f));
        toast.text = "Welcome back!";
        toast.enabled = false;

        Button tapButton = MakeButton("Tap Button", game.transform, font, "TAP!", 90, Green);
        Place((RectTransform)tapButton.transform, new Vector2(0.27f, 0.45f), Vector2.zero, new Vector2(340f, 340f));

        Button resetButton = MakeButton("Reset Button", game.transform, font, "Reset coins", 34, Grey);
        Place((RectTransform)resetButton.transform, new Vector2(0.14f, 0.08f), Vector2.zero, new Vector2(300f, 110f));

        Button clearButton = MakeButton("Clear Log Button", game.transform, font, "Clear log", 34, Grey);
        Place((RectTransform)clearButton.transform, new Vector2(0.40f, 0.08f), Vector2.zero, new Vector2(300f, 110f));

        // The lifecycle log: a dark panel on the right half (the project is landscape).
        var panel = new GameObject("Lifecycle Log", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(game.transform, false);
        panel.GetComponent<Image>().color = new Color32(0, 0, 0, 140);
        var panelRect = (RectTransform)panel.transform;
        panelRect.anchorMin = new Vector2(0.56f, 0f);
        panelRect.anchorMax = new Vector2(1f, 1f);
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Text logText = MakeText("Log Text", panel.transform, font, 30, TextAnchor.LowerLeft, new Color32(190, 230, 255, 255));
        logText.fontStyle = FontStyle.Normal;
        Stretch(logText.rectTransform, 24f, 16f);

        // The scripts.
        var timer = timerText.gameObject.AddComponent<RoundTimer>();
        Wire(timer, "timerText", timerText);

        var lifecycleGame = coinText.gameObject.AddComponent<LifecycleGame>();
        Wire(lifecycleGame, "coinText", coinText);
        Wire(lifecycleGame, "timer", timer);

        var gift = toast.gameObject.AddComponent<WelcomeBackGift>();
        Wire(gift, "game", lifecycleGame);
        Wire(gift, "toast", toast);

        var log = panel.AddComponent<LifecycleLog>();
        Wire(log, "label", logText);

        UnityEventTools.AddPersistentListener(tapButton.onClick, lifecycleGame.Tap);
        UnityEventTools.AddPersistentListener(resetButton.onClick, lifecycleGame.ResetCoins);
        UnityEventTools.AddPersistentListener(clearButton.onClick, log.Clear);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.Refresh();
        Debug.Log("03_Lifecycle is ready. Build it to a phone, then read the symptom cards in the README.");
    }

    static Canvas MakeCanvas(string name)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        return canvas;
    }

    static Text MakeText(string name, Transform parent, Font font, int size, TextAnchor alignment, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var text = go.GetComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.alignment = alignment;
        text.color = color;
        text.raycastTarget = false;
        return text;
    }

    static Button MakeButton(string name, Transform parent, Font font, string label, int size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = color;
        Text text = MakeText("Label", go.transform, font, size, TextAnchor.MiddleCenter, Color.white);
        Stretch(text.rectTransform, 0f, 0f);
        text.text = label;
        return go.GetComponent<Button>();
    }

    static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, anchor.y >= 1f ? 1f : 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    static void Stretch(RectTransform rect, float sides, float topBottom)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(sides, topBottom);
        rect.offsetMax = new Vector2(-sides, -topBottom);
    }

    // Sets a private [SerializeField] the way the Inspector would.
    static void Wire(Object target, string field, Object value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(field).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}

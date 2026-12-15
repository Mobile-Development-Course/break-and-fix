using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Builds the 05_Consent exercise in one click: Tools → Break and Fix → Create 05_Consent scene.
// The scene is made by code into Assets/Generated (never committed), so git pull stays clean.
public static class ConsentSceneBuilder
{
    const string GeneratedFolder = "Assets/Generated";
    const string ScenePath = GeneratedFolder + "/05_Consent.unity";

    static readonly Color32 Background = new Color32(24, 34, 58, 255);
    static readonly Color32 Green = new Color32(58, 170, 92, 255);
    static readonly Color32 Blue = new Color32(0, 147, 216, 255);
    static readonly Color32 Red = new Color32(217, 69, 43, 255);
    static readonly Color32 Grey = new Color32(80, 90, 110, 255);
    static readonly Color32 Gold = new Color32(255, 205, 50, 255);
    static readonly Color32 Card = new Color32(246, 244, 241, 255);
    static readonly Color32 Dark = new Color32(61, 56, 55, 255);

    [MenuItem("Tools/Break and Fix/Create 05_Consent scene")]
    static void Create()
    {
        if (File.Exists(ScenePath))
        {
            // 0 = Open it, 1 = Cancel (also Esc or closing the window), 2 = Build again.
            int choice = EditorUtility.DisplayDialogComplex("05_Consent",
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

        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Canvas canvas = MakeCanvas("Canvas");

        var game = new GameObject("Game", typeof(RectTransform));
        game.transform.SetParent(canvas.transform, false);
        Stretch((RectTransform)game.transform, 40f, 100f);

        Text levelText = MakeText("Level Text", game.transform, font, 96, TextAnchor.MiddleCenter, Gold);
        Place(levelText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(900f, 130f));
        levelText.text = "Level 1";

        Button playButton = MakeButton("Play Button", game.transform, font, "Play a level", 64, Green);
        Place((RectTransform)playButton.transform, new Vector2(0.5f, 0.80f), Vector2.zero, new Vector2(700f, 200f));

        Text settingsTitle = MakeText("Settings Title", game.transform, font, 44, TextAnchor.MiddleLeft, Color.white);
        Place(settingsTitle.rectTransform, new Vector2(0.5f, 0.68f), Vector2.zero, new Vector2(860f, 70f));
        settingsTitle.text = "Settings";

        Button shareButton = MakeButton("Share Button", game.transform, font, "Share my data: not asked", 42, Blue);
        Place((RectTransform)shareButton.transform, new Vector2(0.5f, 0.615f), Vector2.zero, new Vector2(860f, 120f));
        Text shareLabel = shareButton.GetComponentInChildren<Text>();

        Button deleteButton = MakeButton("Delete Button", game.transform, font, "Delete my data", 42, Red);
        Place((RectTransform)deleteButton.transform, new Vector2(0.5f, 0.54f), Vector2.zero, new Vector2(860f, 120f));

        Button freshButton = MakeButton("Fresh Install Button", game.transform, font, "Fresh install (test)", 32, Grey);
        Place((RectTransform)freshButton.transform, new Vector2(0.5f, 0.475f), Vector2.zero, new Vector2(520f, 90f));

        // The network log: a dark panel at the bottom.
        var logPanel = new GameObject("Network Log", typeof(RectTransform), typeof(Image));
        logPanel.transform.SetParent(game.transform, false);
        logPanel.GetComponent<Image>().color = new Color32(0, 0, 0, 150);
        var logRect = (RectTransform)logPanel.transform;
        logRect.anchorMin = new Vector2(0f, 0f);
        logRect.anchorMax = new Vector2(1f, 0.43f);
        logRect.offsetMin = Vector2.zero;
        logRect.offsetMax = Vector2.zero;

        Text logTitle = MakeText("Log Title", logPanel.transform, font, 30, TextAnchor.UpperLeft, Color.white);
        Place(logTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -12f), new Vector2(940f, 44f));
        logTitle.text = "What leaves the phone";

        Text logText = MakeText("Log Text", logPanel.transform, font, 25, TextAnchor.LowerLeft, Color.white);
        logText.fontStyle = FontStyle.Normal;
        logText.supportRichText = true;
        logText.horizontalOverflow = HorizontalWrapMode.Wrap;
        logText.verticalOverflow = VerticalWrapMode.Truncate;
        var logTextRect = logText.rectTransform;
        logTextRect.anchorMin = Vector2.zero;
        logTextRect.anchorMax = Vector2.one;
        logTextRect.offsetMin = new Vector2(20f, 14f);
        logTextRect.offsetMax = new Vector2(-20f, -64f);

        // The first-launch question: a dark cover with a card. Yes and No look the same on purpose.
        var popup = new GameObject("Consent Popup", typeof(RectTransform), typeof(Image));
        popup.transform.SetParent(canvas.transform, false);
        popup.GetComponent<Image>().color = new Color32(0, 0, 0, 190);
        Stretch((RectTransform)popup.transform, 0f, 0f);

        var card = new GameObject("Card", typeof(RectTransform), typeof(Image));
        card.transform.SetParent(popup.transform, false);
        card.GetComponent<Image>().color = Card;
        Place((RectTransform)card.transform, new Vector2(0.5f, 0.55f), Vector2.zero, new Vector2(920f, 900f));

        Text cardTitle = MakeText("Title", card.transform, font, 56, TextAnchor.MiddleCenter, Dark);
        Place(cardTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(840f, 90f));
        cardTitle.text = "Can we use your data?";

        Text cardBody = MakeText("Body", card.transform, font, 36, TextAnchor.UpperLeft, Dark);
        cardBody.fontStyle = FontStyle.Normal;
        Place(cardBody.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -160f), new Vector2(820f, 440f));
        cardBody.text =
            "We'd like to:\n" +
            "• send game events with a player ID, to learn which levels are too hard\n" +
            "• show ads picked for you, using your phone's advertising ID\n\n" +
            "You can change this any time in Settings. The game works the same either way.";

        Button yesButton = MakeButton("Yes Button", card.transform, font, "Yes", 52, Blue);
        Place((RectTransform)yesButton.transform, new Vector2(0.27f, 0.12f), Vector2.zero, new Vector2(380f, 140f));
        Button noButton = MakeButton("No Button", card.transform, font, "No", 52, Blue);
        Place((RectTransform)noButton.transform, new Vector2(0.73f, 0.12f), Vector2.zero, new Vector2(380f, 140f));

        // The scripts.
        var services = new GameObject("Services");
        var consent = services.AddComponent<ConsentStore>();
        var analytics = services.AddComponent<FakeAnalytics>();
        Wire(analytics, "consent", consent);
        var ads = services.AddComponent<FakeAds>();
        Wire(ads, "consent", consent);
        var cloud = services.AddComponent<FakeCloudSave>();

        var log = logPanel.AddComponent<NetworkLog>();
        Wire(log, "label", logText);

        var levelGame = levelText.gameObject.AddComponent<LevelGame>();
        Wire(levelGame, "levelText", levelText);
        Wire(levelGame, "analytics", analytics);
        Wire(levelGame, "ads", ads);
        Wire(levelGame, "cloud", cloud);

        var settings = settingsTitle.gameObject.AddComponent<PrivacySettings>();
        Wire(settings, "consent", consent);
        Wire(settings, "analytics", analytics);
        Wire(settings, "cloud", cloud);
        Wire(settings, "game", levelGame);
        Wire(settings, "shareLabel", shareLabel);

        var consentPopup = canvas.gameObject.AddComponent<ConsentPopup>();
        Wire(consentPopup, "consent", consent);
        Wire(consentPopup, "panel", popup);

        UnityEventTools.AddPersistentListener(playButton.onClick, levelGame.PlayLevel);
        UnityEventTools.AddPersistentListener(shareButton.onClick, settings.ToggleShare);
        UnityEventTools.AddPersistentListener(deleteButton.onClick, settings.DeleteMyData);
        UnityEventTools.AddPersistentListener(freshButton.onClick, settings.FreshInstall);
        UnityEventTools.AddPersistentListener(yesButton.onClick, consentPopup.Yes);
        UnityEventTools.AddPersistentListener(noButton.onClick, consentPopup.No);

        if (!EditorSceneManager.SaveScene(scene, ScenePath))
        {
            Debug.LogError("05_Consent could not be saved to " + ScenePath + ". Check that Assets/Generated exists, then try again.");
            return;
        }
        AssetDatabase.Refresh();
        Debug.Log("05_Consent is ready. Press Play, then read the symptom cards in the README.");
    }

    static Canvas MakeCanvas(string name)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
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

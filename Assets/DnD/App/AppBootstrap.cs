using UnityEngine;
using UnityEngine.UIElements;

namespace DnD.App
{
    /// <summary>
    /// Starts the app in whatever scene is loaded: creates the UIDocument, its PanelSettings and the controller.
    /// Nothing has to be wired up in the scene by hand.
    /// </summary>
    public static class AppBootstrap
    {
        public const string ThemePath = "DnD/DnDTheme";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Start()
        {
            if (Object.FindAnyObjectByType<AppController>() != null) return;

            Application.targetFrameRate = 60;

            var go = new GameObject("D&D App");
            go.SetActive(false);
            Object.DontDestroyOnLoad(go);

            var document = go.AddComponent<UIDocument>();
            document.panelSettings = CreatePanelSettings();
            go.AddComponent<AppController>();
            if (ScreenshotTour.TryReadArgs()) go.AddComponent<ScreenshotTour>();
            go.SetActive(true);
        }

        static PanelSettings CreatePanelSettings()
        {
            var settings = ScriptableObject.CreateInstance<PanelSettings>();
            settings.name = "D&D Panel Settings";
            settings.themeStyleSheet = Resources.Load<ThemeStyleSheet>(ThemePath);
            if (settings.themeStyleSheet == null) Debug.LogError($"Theme not found at Resources/{ThemePath}.tss");

            // Layout is designed for a ~412 x 915 phone; AppController switches the match axis in landscape.
            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int(412, 915);
            settings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            settings.match = 0f;
            settings.clearColor = true;
            settings.colorClearValue = new Color32(0x3A, 0x22, 0x16, 0xFF);
            return settings;
        }
    }
}

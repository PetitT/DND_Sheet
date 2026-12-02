using System;
using System.Collections.Generic;
using DnD.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace DnD.App
{
    public interface IScreen
    {
        VisualElement Root { get; }
        /// <summary>Handle the back button. Return false to let the app go to the previous screen.</summary>
        bool Back();
    }

    /// <summary>Owns the character list, saving, navigation, the back button and safe-area layout.</summary>
    [RequireComponent(typeof(UIDocument))]
    public class AppController : MonoBehaviour
    {
        const long SaveDelayMs = 400;

        UIDocument document;
        VisualElement appRoot;
        VisualElement screenHost;
        IScreen current;
        CharacterStore store;
        readonly HashSet<Character> dirty = new HashSet<Character>();
        IVisualElementScheduledItem pendingSave;
        Rect lastSafeArea;
        Vector2Int lastScreenSize;
        Vector2 lastPanelSize;

        /// <summary>Set before Start to keep data somewhere other than persistentDataPath (used by the screenshot tour).</summary>
        public static string DataRootOverride;

        public List<Character> Characters { get; private set; } = new List<Character>();
        public CharacterStore Store => store;
        public IScreen Current => current;

        InputAction backAction;

        void OnEnable()
        {
            document = GetComponent<UIDocument>();
            // On Android the system back button/gesture arrives as Escape. An action (rather than polling
            // wasPressedThisFrame) also catches presses that go down and up within a single frame.
            backAction = new InputAction("Back", InputActionType.Button, "<Keyboard>/escape");
            backAction.performed += _ => Back();
            backAction.Enable();
        }

        void Start()
        {
            store = new CharacterStore(DataRootOverride);
            try
            {
                Characters = store.LoadAll();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }

            var root = document.rootVisualElement;
            root.Clear();
            appRoot = Ui.Div("app").Into(root);
            screenHost = Ui.Div("screen-host").Into(appRoot);
            var overlay = Ui.Div("overlay").Into(appRoot);
            overlay.pickingMode = PickingMode.Ignore;
            Dialogs.Init(overlay);

            ShowList();
        }

        void Update()
        {
            UpdateLayout();
        }

        void OnApplicationPause(bool paused)
        {
            if (paused) FlushSaves();
        }

        void OnApplicationQuit() => FlushSaves();

        void OnDisable()
        {
            FlushSaves();
            backAction?.Dispose();
            backAction = null;
        }

        // ---------------------------------------------------------------- navigation

        public void ShowList()
        {
            Show(new CharacterListScreen(this));
        }

        public void OpenCharacter(Character c)
        {
            Show(new SheetScreen(this, c));
        }

        void Show(IScreen screen)
        {
            Dialogs.CloseAll();
            screenHost.Clear();
            current = screen;
            screenHost.Add(screen.Root);
        }

        public void Back()
        {
            if (Dialogs.CloseTop()) return;
            if (current != null && current.Back()) return;
            if (current is SheetScreen)
            {
                FlushSaves();
                ShowList();
                return;
            }
#if !UNITY_EDITOR
            Application.Quit();
#endif
        }

        // ---------------------------------------------------------------- characters & saving

        public Character Create(string name, string raceId, string classId)
        {
            var c = CharacterFactory.Create(name, raceId, classId);
            Characters.Insert(0, c);
            SaveNow(c);
            return c;
        }

        public void AddCharacter(Character c)
        {
            Characters.Add(c);
            SaveNow(c);
        }

        public void ShowCreateDialog()
        {
            if (current is CharacterListScreen list) list.ShowCreate();
        }

        public void Delete(Character c)
        {
            dirty.Remove(c);
            Characters.Remove(c);
            Try(() => store.Delete(c), "delete");
        }

        public Character Duplicate(Character c)
        {
            var copy = CharacterStore.Duplicate(c);
            Characters.Insert(Characters.IndexOf(c) + 1, copy);
            SaveNow(copy);
            return copy;
        }

        public Character Import(string json)
        {
            var c = store.Import(json, Characters);
            Characters.Insert(0, c);
            return c;
        }

        /// <summary>Schedules a save shortly after the last change, so rapid taps write once.</summary>
        public void MarkDirty(Character c)
        {
            dirty.Add(c);
            pendingSave?.Pause();
            pendingSave = appRoot.schedule.Execute(FlushSaves).StartingIn(SaveDelayMs);
        }

        public void FlushSaves()
        {
            if (dirty.Count == 0 || store == null) return;
            foreach (var c in dirty) Try(() => store.Save(c), "save");
            dirty.Clear();
        }

        void SaveNow(Character c) => Try(() => store.Save(c), "save");

        static void Try(Action action, string what)
        {
            try
            {
                action();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                Dialogs.Toast($"Couldn't {what}: {e.Message}");
            }
        }

        // ---------------------------------------------------------------- layout

        /// <summary>Keeps content inside the phone's safe area and picks the scaling axis for the orientation.</summary>
        void UpdateLayout()
        {
            var size = new Vector2Int(Screen.width, Screen.height);
            var safe = Screen.safeArea;
            if (appRoot?.panel == null || size.x <= 0 || size.y <= 0) return;

            // Portrait scales to width; landscape (desktop windows) scales to height and centers a column.
            bool landscape = size.x > size.y;
            float match = landscape ? 1f : 0f;
            if (document.panelSettings.match != match) document.panelSettings.match = match;
            appRoot.EnableInClassList("landscape", landscape);

            var panelSize = appRoot.panel.visualTree.layout.size;
            if (float.IsNaN(panelSize.x) || panelSize.x <= 0) return;
            if (safe == lastSafeArea && size == lastScreenSize && panelSize == lastPanelSize) return;
            lastSafeArea = safe;
            lastScreenSize = size;
            lastPanelSize = panelSize;

            // Screen.safeArea is in pixels with y going up; the panel uses scaled units with y going down.
            float sx = panelSize.x / size.x;
            float sy = panelSize.y / size.y;
            appRoot.style.paddingLeft = safe.xMin * sx;
            appRoot.style.paddingRight = (size.x - safe.xMax) * sx;
            appRoot.style.paddingTop = (size.y - safe.yMax) * sy;
            appRoot.style.paddingBottom = safe.yMin * sy;
        }
    }
}

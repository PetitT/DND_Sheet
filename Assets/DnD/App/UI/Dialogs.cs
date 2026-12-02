using System;
using System.Collections.Generic;
using DnD.Core;
using UnityEngine.UIElements;

namespace DnD.App
{
    /// <summary>Modal dialogs, pickers and toasts, drawn on an overlay layer above the screens.</summary>
    public static class Dialogs
    {
        public class Handle
        {
            internal VisualElement scrim;
            public VisualElement Body { get; internal set; }

            public void Close()
            {
                if (scrim?.parent == null) return;
                scrim.RemoveFromHierarchy();
                open.Remove(this);
            }
        }

        public struct DialogButton
        {
            public string text;
            public Action action;
            public string cls;
            /// <summary>Keep the dialog open after the action runs.</summary>
            public bool keepOpen;

            public DialogButton(string text, Action action = null, string cls = null, bool keepOpen = false)
            {
                this.text = text;
                this.action = action;
                this.cls = cls;
                this.keepOpen = keepOpen;
            }
        }

        static VisualElement layer;
        static Label toast;
        static IVisualElementScheduledItem toastHide;
        static readonly List<Handle> open = new List<Handle>();

        public static bool IsOpen => open.Count > 0;

        public static void Init(VisualElement overlayLayer)
        {
            layer = overlayLayer;
            open.Clear();
            toast = Ui.Text("", "toast", "hidden").Into(layer);
            toast.pickingMode = PickingMode.Ignore;
        }

        /// <summary>Closes the topmost dialog. Returns false if none was open.</summary>
        public static bool CloseTop()
        {
            if (open.Count == 0) return false;
            open[open.Count - 1].Close();
            return true;
        }

        public static void CloseAll()
        {
            while (CloseTop()) { }
        }

        public static Handle Show(string title, Action<VisualElement, Handle> build, params DialogButton[] buttons)
        {
            var handle = new Handle();
            var scrim = Ui.Div("scrim");
            scrim.RegisterCallback<ClickEvent>(e =>
            {
                if (e.target == scrim) handle.Close();
            });
            var dialog = Ui.Div("dialog").Into(scrim);
            dialog.Add(new CornerFlourish());
            if (!string.IsNullOrEmpty(title))
            {
                Ui.Text(title, "dialog-title").Into(dialog);
                dialog.Add(new Divider());
            }
            var scroll = new ScrollView(ScrollViewMode.Vertical).Cls("dialog-scroll").Into(dialog);
            scroll.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            handle.Body = scroll.contentContainer;
            handle.scrim = scrim;
            build?.Invoke(scroll.contentContainer, handle);

            if (buttons != null && buttons.Length > 0)
            {
                var row = Ui.Row("dialog-buttons").Into(dialog);
                foreach (var b in buttons)
                {
                    var button = b;
                    Ui.Btn(button.text, () =>
                    {
                        // Let delayed text fields commit before the action reads them.
                        handle.scrim.focusController?.focusedElement?.Blur();
                        button.action?.Invoke();
                        if (!button.keepOpen) handle.Close();
                    }, button.cls ?? "btn-flat").Into(row);
                }
            }

            // Insert below the toast so toasts stay visible.
            layer.Insert(Math.Max(0, layer.IndexOf(toast)), scrim);
            open.Add(handle);
            return handle;
        }

        public static void Message(string title, string message) =>
            Show(title, (body, _) => Ui.Text(message, "dialog-text").Into(body), new DialogButton("OK", null, "btn-primary"));

        public static void Confirm(string title, string message, string confirmText, Action onConfirm, bool destructive = false) =>
            Show(title, (body, _) => Ui.Text(message, "dialog-text").Into(body),
                new DialogButton("Cancel"),
                new DialogButton(confirmText, onConfirm, destructive ? "btn-danger" : "btn-primary"));

        public static void Prompt(string title, string label, string initial, Action<string> onOk, bool multiline = false)
        {
            TextField field = null;
            Show(title, (body, _) =>
            {
                field = new TextField(label) { value = initial ?? "", multiline = multiline }.Cls("field").Into(body);
                if (multiline) field.AddToClassList("field-multiline");
                field.schedule.Execute(() => field.Focus()).StartingIn(50);
            },
            new DialogButton("Cancel"),
            new DialogButton("OK", () => onOk(field.value), "btn-primary"));
        }

        /// <summary>A searchable list. Tapping a row picks it and closes the dialog.</summary>
        public static void Pick<T>(string title, IReadOnlyList<T> items, Func<T, string> name, Func<T, string> detail,
            Action<T> onPick, Action<VisualElement, Handle> header = null)
        {
            Show(title, (body, handle) =>
            {
                header?.Invoke(body, handle);
                var search = new TextField { value = "" }.Cls("field", "search-field").Into(body);
                search.textEdition.placeholder = "Search";
                var list = Ui.Div("pick-list").Into(body);

                void Fill(string filter)
                {
                    list.Clear();
                    int shown = 0;
                    foreach (var item in items)
                    {
                        string n = name(item);
                        string d = detail?.Invoke(item) ?? "";
                        if (!string.IsNullOrEmpty(filter) &&
                            n.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 &&
                            d.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;
                        var row = Ui.Div("pick-row", "tappable").Into(list);
                        Ui.Text(n, "pick-name").Into(row);
                        if (!string.IsNullOrEmpty(d)) Ui.Text(d, "pick-detail").Into(row);
                        var picked = item;
                        row.RegisterCallback<ClickEvent>(_ =>
                        {
                            handle.Close();
                            onPick(picked);
                        });
                        shown++;
                    }
                    if (shown == 0) Ui.Text("Nothing matches.", "empty-text").Into(list);
                }

                search.RegisterValueChangedCallback(e => Fill(e.newValue));
                Fill("");
            }, new DialogButton("Cancel"));
        }

        /// <summary>Shows how a number is built, e.g. AC = 10 base + 5 armor + 2 Dex.</summary>
        public static void Explain(string caption, string value, Stat stat)
        {
            Show($"{caption}  {value}", (body, _) =>
            {
                if (stat.parts.Count == 0) Ui.Text("Nothing modifies this value.", "dialog-text").Into(body);
                foreach (var p in stat.parts)
                {
                    var row = Ui.Row("explain-row").Into(body);
                    Ui.Text(p.label, "explain-label").Into(row);
                    Ui.Text(Srd.FormatBonus(p.value), "explain-value").Into(row);
                }
            }, new DialogButton("Close", null, "btn-primary"));
        }

        public static void Toast(string message, long durationMs = 2500)
        {
            if (toast == null) return;
            toast.text = message;
            toast.RemoveFromClassList("hidden");
            toast.BringToFront();
            toastHide?.Pause();
            toastHide = toast.schedule.Execute(() => toast.AddToClassList("hidden")).StartingIn(durationMs);
        }
    }
}

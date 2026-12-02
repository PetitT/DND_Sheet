using System;
using DnD.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace DnD.App
{
    /// <summary>Home screen: every saved character, plus create and import.</summary>
    public class CharacterListScreen : IScreen
    {
        readonly AppController app;
        readonly VisualElement root;
        readonly VisualElement list;

        public VisualElement Root => root;

        public CharacterListScreen(AppController app)
        {
            this.app = app;
            root = Ui.Div("screen");

            var bar = Ui.Row("top-bar").Into(root);
            Ui.Text("Characters", "top-title").Into(bar);
            bar.Add(Ui.Spacer());
            Ui.Btn("Import", ShowImport, "btn-flat").Into(bar);

            var scroll = new ScrollView(ScrollViewMode.Vertical).Cls("content").Into(root);
            scroll.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            list = scroll.contentContainer;

            Ui.Btn("+  New character", ShowCreate, "btn-primary", "fab").Into(root);
            Refresh();
        }

        public bool Back() => false;

        void Refresh()
        {
            list.Clear();
            list.AddToClassList("list-content");
            if (app.Characters.Count == 0)
            {
                var empty = Ui.Div("empty-state").Into(list);
                Ui.Text("No characters yet", "empty-title").Into(empty);
                Ui.Text("Create your first adventurer, or import one exported from another device.", "empty-text").Into(empty);
                Ui.Btn("Add example characters", () =>
                {
                    foreach (var sample in SampleCharacters.Create()) app.AddCharacter(sample);
                    Refresh();
                }, "btn-flat", "empty-action").Into(empty);
                return;
            }
            foreach (var c in app.Characters) list.Add(BuildCard(c));
        }

        VisualElement BuildCard(Character c)
        {
            var sheet = CharacterCalculator.Calculate(c);
            var card = Ui.Row("char-card", "tappable");
            card.Add(new CornerFlourish());
            card.RegisterCallback<ClickEvent>(_ => app.OpenCharacter(c));

            var badge = Ui.Div("level-badge").Into(card);
            badge.Add(new D20Badge(sheet.level.ToString()));
            Ui.Text("Level", "level-badge-caption").Into(badge);

            var info = Ui.Div("char-info").Into(card);
            Ui.Text(string.IsNullOrWhiteSpace(c.name) ? "Unnamed" : c.name, "char-name").Into(info);
            Ui.Text($"{sheet.race.name}  ·  {sheet.ClassSummary}", "char-detail").Into(info);

            int max = Math.Max(1, sheet.MaxHp);
            var hpRow = Ui.Row("hp-mini").Into(info);
            var track = Ui.Div("hp-track").Into(hpRow);
            var fill = Ui.Div("hp-fill").Into(track);
            float pct = Mathf.Clamp01((float)sheet.CurrentHp / max);
            fill.style.width = Length.Percent(pct * 100f);
            fill.EnableInClassList("hp-low", pct <= 0.25f);
            Ui.Text(sheet.MaxHp > 0 ? $"{sheet.CurrentHp}/{sheet.MaxHp} HP" : "HP not set", "hp-mini-text").Into(hpRow);

            var more = Ui.IconBtn(Icon.Kind.Dots, () => ShowActions(c), "more-btn").Into(card);
            more.RegisterCallback<ClickEvent>(e => e.StopPropagation());
            return card;
        }

        void ShowActions(Character c)
        {
            Dialogs.Show(c.name, (body, handle) =>
            {
                Ui.Btn("Open", () => { handle.Close(); app.OpenCharacter(c); }, "btn-flat", "menu-item").Into(body);
                Ui.Btn("Duplicate", () =>
                {
                    handle.Close();
                    app.Duplicate(c);
                    Refresh();
                    Dialogs.Toast("Character duplicated");
                }, "btn-flat", "menu-item").Into(body);
                Ui.Btn("Export (copy to clipboard)", () => { handle.Close(); Export(c); }, "btn-flat", "menu-item").Into(body);
                Ui.Btn("Delete", () =>
                {
                    handle.Close();
                    Dialogs.Confirm("Delete character?",
                        $"{c.name} will be removed from this device. Export it first if you want a backup.",
                        "Delete", () =>
                        {
                            app.Delete(c);
                            Refresh();
                            Dialogs.Toast($"{c.name} deleted");
                        }, destructive: true);
                }, "btn-flat", "menu-item", "menu-danger").Into(body);
            }, new Dialogs.DialogButton("Close"));
        }

        void Export(Character c)
        {
            try
            {
                string path = app.Store.Export(c);
                GUIUtility.systemCopyBuffer = CharacterStore.ToJson(c, pretty: true);
                Dialogs.Message("Exported",
                    $"{c.name} was copied to the clipboard. Paste it into a message or note to back it up or move it to another device.\n\nA file was also saved to:\n{path}");
            }
            catch (Exception e)
            {
                Dialogs.Message("Export failed", e.Message);
            }
        }

        void ShowImport()
        {
            TextField field = null;
            Dialogs.Show("Import character", (body, _) =>
            {
                Ui.Text("Paste a character that was exported from this app.", "dialog-text").Into(body);
                field = new TextField { multiline = true, value = "" }.Cls("field", "field-multiline", "import-field").Into(body);
                Ui.Btn("Paste from clipboard", () => field.value = GUIUtility.systemCopyBuffer ?? "", "btn-flat").Into(body);
            },
            new Dialogs.DialogButton("Cancel"),
            new Dialogs.DialogButton("Import", () =>
            {
                try
                {
                    var c = app.Import(field.value);
                    Refresh();
                    Dialogs.Toast($"{c.name} imported");
                }
                catch (Exception e)
                {
                    Dialogs.Message("Couldn't import", "That text isn't a valid character export.\n\n" + e.Message);
                }
            }, "btn-primary"));
        }

        public void ShowCreate()
        {
            string name = "";
            int race = 0;
            int cls = Ui.IndexOf(Srd.Classes, x => x.id == "fighter");
            Dialogs.Show("New character", (body, _) =>
            {
                var nameField = new TextField("Name") { value = "" }.Cls("field").Into(body);
                nameField.RegisterValueChangedCallback(e => name = e.newValue);
                Ui.Dropdown("Race", Ui.Names(Srd.Races, r => r.name), race, i => race = i).Into(body);
                Ui.Dropdown("Class", Ui.Names(Srd.Classes, x => x.name), cls, i => cls = i).Into(body);
                Ui.Text("You'll start at 1st level with the class's usual weapons and armor. Set ability scores on the Bio tab.", "hint").Into(body);
            },
            new Dialogs.DialogButton("Cancel"),
            new Dialogs.DialogButton("Create", () =>
            {
                var c = app.Create(name, Srd.Races[race].id, Srd.Classes[cls].id);
                app.OpenCharacter(c);
            }, "btn-primary"));
        }
    }
}

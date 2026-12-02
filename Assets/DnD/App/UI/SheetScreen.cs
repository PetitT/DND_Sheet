using System;
using System.Collections.Generic;
using DnD.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace DnD.App
{
    /// <summary>One character: a header, a tab bar and the current tab's content.</summary>
    public class SheetScreen : IScreen
    {
        public enum Tab { Stats, Skills, Feats, Gear, Spells, Bio }

        static Tab lastTab = Tab.Stats;

        readonly AppController app;
        readonly VisualElement root;
        readonly Label title;
        readonly Label subtitle;
        readonly ScrollView scroll;
        readonly VisualElement tabBar;
        readonly Dictionary<Tab, Button> tabButtons = new Dictionary<Tab, Button>();
        Tab tab;

        public Character C { get; }
        public CharacterSheet S { get; private set; }
        public AppController App => app;
        public VisualElement Root => root;

        public SheetScreen(AppController app, Character character)
        {
            this.app = app;
            C = character;
            S = CharacterCalculator.Calculate(C);

            root = Ui.Div("screen");
            var bar = Ui.Row("top-bar").Into(root);
            Ui.IconBtn(Icon.Kind.Back, app.Back, "back-btn").Into(bar);
            var titles = Ui.Div("top-titles").Into(bar);
            title = Ui.Text("", "top-title").Into(titles);
            subtitle = Ui.Text("", "top-subtitle").Into(titles);

            scroll = new ScrollView(ScrollViewMode.Vertical).Cls("content").Into(root);
            scroll.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;

            tabBar = Ui.Row("tab-bar").Into(root);
            foreach (Tab t in Enum.GetValues(typeof(Tab)))
            {
                var t1 = t;
                var button = new Button(() => SelectTab(t1, resetScroll: true)).Cls("tab").Into(tabBar);
                button.Add(new Icon(TabIcon(t)));
                Ui.Text(t.ToString(), "tab-label").Into(button);
                tabButtons[t] = button;
            }

            tab = lastTab;
            Rebuild();
        }

        static Icon.Kind TabIcon(Tab t) => t switch
        {
            Tab.Stats => Icon.Kind.Shield,
            Tab.Skills => Icon.Kind.Scroll,
            Tab.Feats => Icon.Kind.Star,
            Tab.Gear => Icon.Kind.Sword,
            Tab.Spells => Icon.Kind.Sparkle,
            _ => Icon.Kind.Book,
        };

        public bool Back()
        {
            if (tab == Tab.Stats) return false;
            SelectTab(Tab.Stats, resetScroll: true);
            return true;
        }

        public void SelectTab(Tab t, bool resetScroll)
        {
            tab = t;
            lastTab = t;
            if (resetScroll) scroll.scrollOffset = Vector2.zero;
            Rebuild();
        }

        public void ScrollToBottom() =>
            scroll.scrollOffset = new Vector2(0, Mathf.Max(0, scroll.contentContainer.layout.height - scroll.contentViewport.layout.height));

        /// <summary>Call after changing the character: saves (debounced), recalculates and redraws.</summary>
        public void Changed()
        {
            app.MarkDirty(C);
            S = CharacterCalculator.Calculate(C);
            Rebuild();
        }

        void Rebuild()
        {
            title.text = string.IsNullOrWhiteSpace(C.name) ? "Unnamed" : C.name;
            subtitle.text = $"Level {S.level} {S.race.name}  ·  {S.ClassSummary}";

            bool caster = S.casters.Count > 0 || C.spells.Count > 0;
            tabButtons[Tab.Spells].EnableInClassList("hidden", !caster);
            if (tab == Tab.Spells && !caster) tab = Tab.Stats;
            foreach (var kv in tabButtons) kv.Value.EnableInClassList("tab-selected", kv.Key == tab);

            var offset = scroll.scrollOffset;
            var content = scroll.contentContainer;
            content.Clear();
            content.AddToClassList("sheet-content");
            switch (tab)
            {
                case Tab.Stats: StatsTab.Build(this, content); break;
                case Tab.Skills: SkillsTab.Build(this, content); break;
                case Tab.Feats: FeatsTab.Build(this, content); break;
                case Tab.Gear: GearTab.Build(this, content); break;
                case Tab.Spells: SpellsTab.Build(this, content); break;
                case Tab.Bio: BioTab.Build(this, content); break;
            }
            // Keep the reading position when a tap redraws the tab.
            scroll.schedule.Execute(() => scroll.scrollOffset = offset);
        }
    }
}

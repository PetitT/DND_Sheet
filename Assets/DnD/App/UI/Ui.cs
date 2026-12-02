using System;
using System.Collections.Generic;
using DnD.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace DnD.App
{
    /// <summary>Small factory helpers so screens read as layout, not boilerplate. All styling is in App.uss.</summary>
    public static class Ui
    {
        public static T Cls<T>(this T e, params string[] classes) where T : VisualElement
        {
            foreach (var c in classes)
                if (!string.IsNullOrEmpty(c)) e.AddToClassList(c);
            return e;
        }

        public static T Into<T>(this T e, VisualElement parent) where T : VisualElement
        {
            parent.Add(e);
            return e;
        }

        public static VisualElement Div(params string[] classes) => new VisualElement().Cls(classes);

        public static VisualElement Row(params string[] classes) => Div(classes).Cls("row");

        public static Label Text(string text, params string[] classes) => new Label(text).Cls(classes);

        public static Button Btn(string text, Action onClick, params string[] classes) =>
            new Button(onClick) { text = text }.Cls("btn").Cls(classes);

        public static VisualElement Spacer() => Div("spacer");

        /// <summary>A parchment card with corner flourishes.</summary>
        public static VisualElement Card(VisualElement parent, params string[] classes)
        {
            var card = Div("card").Cls(classes).Into(parent);
            card.Add(new CornerFlourish());
            return card;
        }

        /// <summary>A titled card with an ornamental divider under the title. Content goes into the returned element.</summary>
        public static VisualElement Section(VisualElement parent, string title, string subtitle = null, Button action = null)
        {
            var card = Card(parent);
            if (title != null)
            {
                var header = Row("card-header").Into(card);
                var titles = Div("card-titles").Into(header);
                Text(title, "card-title").Into(titles);
                if (!string.IsNullOrEmpty(subtitle)) Text(subtitle, "card-subtitle").Into(titles);
                if (action != null) header.Add(action.Cls("btn-small"));
                card.Add(new Divider());
            }
            return card;
        }

        /// <summary>A button showing only a drawn icon.</summary>
        public static Button IconBtn(Icon.Kind kind, Action onClick, params string[] classes)
        {
            var b = new Button(onClick).Cls("btn", "btn-icon").Cls(classes);
            b.Add(new Icon(kind));
            return b;
        }

        public static TextField Field(string label, string value, Action<string> onCommit, bool multiline = false)
        {
            var f = new TextField(label) { value = value ?? "", isDelayed = true, multiline = multiline }.Cls("field");
            if (multiline) f.AddToClassList("field-multiline");
            f.RegisterValueChangedCallback(e => onCommit(e.newValue));
            return f;
        }

        public static IntegerField IntField(string label, int value, Action<int> onCommit)
        {
            var f = new IntegerField(label) { value = value, isDelayed = true }.Cls("field", "field-number");
            f.keyboardType = TouchScreenKeyboardType.NumberPad;
            f.RegisterValueChangedCallback(e => onCommit(e.newValue));
            return f;
        }

        public static FloatField FloatField(string label, float value, Action<float> onCommit)
        {
            var f = new FloatField(label) { value = value, isDelayed = true }.Cls("field", "field-number");
            f.keyboardType = TouchScreenKeyboardType.DecimalPad;
            f.RegisterValueChangedCallback(e => onCommit(e.newValue));
            return f;
        }

        public static DropdownField Dropdown(string label, List<string> choices, int index, Action<int> onChange)
        {
            var d = new DropdownField(label, choices, Mathf.Clamp(index, 0, Math.Max(0, choices.Count - 1))).Cls("field", "field-dropdown");
            d.RegisterValueChangedCallback(_ => onChange(d.index));
            return d;
        }

        public static Toggle Toggle(string label, bool value, Action<bool> onChange)
        {
            var t = new Toggle(label) { value = value }.Cls("toggle");
            t.RegisterValueChangedCallback(e => onChange(e.newValue));
            return t;
        }

        /// <summary>[-] value [+]</summary>
        public static VisualElement Stepper(string value, Action minus, Action plus, bool canMinus = true, bool canPlus = true)
        {
            var row = Row("stepper");
            var m = Btn("-", minus, "stepper-btn").Into(row);
            m.SetEnabled(canMinus);
            Text(value, "stepper-value").Into(row);
            var p = Btn("+", plus, "stepper-btn").Into(row);
            p.SetEnabled(canPlus);
            return row;
        }

        /// <summary>A tappable box with a small caption and a big number; tapping explains how the number is built.</summary>
        public static VisualElement StatBox(string caption, string value, Stat stat, string extraClass = null)
        {
            var box = Div("stat-box").Cls(extraClass);
            Text(caption, "stat-caption").Into(box);
            Text(value, "stat-value").Into(box);
            if (stat != null)
            {
                box.AddToClassList("tappable");
                box.RegisterCallback<ClickEvent>(_ => Dialogs.Explain(caption, value, stat));
            }
            return box;
        }

        public static string Signed(int v) => Srd.FormatBonus(v);

        public static string Weight(float lb) => lb == Mathf.Round(lb) ? $"{lb:0} lb" : $"{lb:0.##} lb";

        public static string Gp(float gp) => gp >= 1 || gp == 0 ? $"{gp:0.##} gp" : gp >= 0.1f ? $"{gp * 10:0.#} sp" : $"{gp * 100:0} cp";

        public static List<string> Names<T>(IReadOnlyList<T> items, Func<T, string> name)
        {
            var list = new List<string>(items.Count);
            foreach (var i in items) list.Add(name(i));
            return list;
        }

        public static int IndexOf<T>(IReadOnlyList<T> items, Func<T, bool> match)
        {
            for (int i = 0; i < items.Count; i++) if (match(items[i])) return i;
            return -1;
        }
    }
}

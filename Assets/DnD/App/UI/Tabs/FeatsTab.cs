using System;
using System.Collections.Generic;
using DnD.Core;
using UnityEngine.UIElements;

namespace DnD.App
{
    /// <summary>Taken feats, and a searchable picker for SRD or custom feats.</summary>
    public static class FeatsTab
    {
        public static void Build(SheetScreen s, VisualElement root)
        {
            var sheet = s.S;
            var c = s.C;

            var summary = Ui.Div("card").Into(root);
            var row = Ui.Row("stat-row").Into(summary);
            int left = sheet.featsAvailable - sheet.featsTaken;
            row.Add(Ui.StatBox("Feats", $"{sheet.featsTaken} / {sheet.featsAvailable}", null, left < 0 ? "stat-bad" : left > 0 ? "stat-accent" : null));
            row.Add(Ui.StatBox("Ability increases", $"{sheet.abilityIncreasesUsed} / {sheet.abilityIncreasesAvailable}", null,
                sheet.abilityIncreasesUsed < sheet.abilityIncreasesAvailable ? "stat-accent" : null));
            Ui.Text("Available feats include class bonus feats (fighter, wizard, monk, ranger) and the human bonus feat. Ability increases are set on the Bio tab.", "hint").Into(summary);

            var list = Ui.Section(root, "Feats", null, Ui.Btn("Add", () => ShowAddFeat(s)));
            if (c.feats.Count == 0) Ui.Text("No feats yet.", "hint").Into(list);
            foreach (var f in c.feats) list.Add(FeatRow(s, f));

            if (sheet.race.traits.Length > 0)
            {
                var traits = Ui.Section(root, $"{sheet.race.name} traits");
                foreach (var t in sheet.race.traits) Ui.Text("•  " + t, "bullet").Into(traits);
            }

            foreach (var cls in sheet.classes)
            {
                if (cls.def == null || cls.def.features.Length == 0) continue;
                var features = Ui.Section(root, $"{cls.name} features", "level in brackets");
                foreach (var t in cls.def.features) Ui.Text("•  " + t, "bullet").Into(features);
            }
        }

        public static string FeatName(FeatEntry f)
        {
            var def = Srd.FindFeat(f.featId);
            string name = def?.name ?? (string.IsNullOrEmpty(f.customName) ? "Custom feat" : f.customName);
            if (string.IsNullOrEmpty(f.parameter)) return name;
            string param = f.parameter;
            if (def?.parameter == FeatParameter.Skill) param = Srd.FindSkill(f.parameter)?.name ?? f.parameter;
            return $"{name} ({param})";
        }

        static VisualElement FeatRow(SheetScreen s, FeatEntry f)
        {
            var def = Srd.FindFeat(f.featId);
            var row = Ui.Div("feat-row", "tappable");
            var head = Ui.Row().Into(row);
            Ui.Text(FeatName(f), "feat-name").Into(head);
            head.Add(Ui.Spacer());
            Ui.Text(def?.type ?? "Custom", "feat-type").Into(head);
            string benefit = def?.benefit ?? f.notes;
            if (!string.IsNullOrEmpty(benefit)) Ui.Text(benefit, "feat-benefit").Into(row);
            if (def == null && f.modifiers.Count > 0)
            {
                var effects = new List<string>();
                foreach (var m in f.modifiers) effects.Add(m.ToString());
                Ui.Text(string.Join(", ", effects), "feat-effects").Into(row);
            }
            row.RegisterCallback<ClickEvent>(_ => ShowFeat(s, f));
            return row;
        }

        static void ShowFeat(SheetScreen s, FeatEntry f)
        {
            var def = Srd.FindFeat(f.featId);
            if (def == null)
            {
                EditCustom(s, f, false);
                return;
            }
            var buttons = new List<Dialogs.DialogButton>
            {
                new Dialogs.DialogButton("Remove", () => { s.C.feats.Remove(f); s.Changed(); }, "btn-danger-flat"),
            };
            if (def.parameter != FeatParameter.None)
                buttons.Add(new Dialogs.DialogButton("Change", () => ChooseParameter(def, p => { f.parameter = p; s.Changed(); }), "btn-flat"));
            buttons.Add(new Dialogs.DialogButton("Close", null, "btn-primary"));

            Dialogs.Show(FeatName(f), (body, _) =>
            {
                Ui.Text(def.type + " feat", "hint").Into(body);
                if (!string.IsNullOrEmpty(def.prerequisites)) Ui.Text("Prerequisites: " + def.prerequisites, "dialog-text").Into(body);
                Ui.Text(def.benefit, "dialog-text").Into(body);
            }, buttons.ToArray());
        }

        public static void ShowAddFeat(SheetScreen s)
        {
            var feats = new List<FeatDef>(Srd.Feats);
            feats.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            Dialogs.Pick("Add feat", feats, f => f.name, f => $"{f.type}. {f.benefit}", def =>
            {
                if (def.parameter == FeatParameter.None)
                {
                    s.C.feats.Add(new FeatEntry(def.id));
                    s.Changed();
                    return;
                }
                ChooseParameter(def, p =>
                {
                    s.C.feats.Add(new FeatEntry(def.id, p));
                    s.Changed();
                });
            }, (body, handle) =>
            {
                Ui.Btn("Create a custom feat", () =>
                {
                    handle.Close();
                    EditCustom(s, new FeatEntry(Srd.CustomFeatId), true);
                }, "btn-flat", "menu-item").Into(body);
            });
        }

        /// <summary>Asks which skill, weapon or school a feat like Skill Focus or Weapon Focus applies to.</summary>
        static void ChooseParameter(FeatDef def, Action<string> onChosen)
        {
            switch (def.parameter)
            {
                case FeatParameter.Skill:
                    Dialogs.Pick($"{def.name}: skill", Srd.Skills, x => x.name, null, x => onChosen(x.id));
                    break;
                case FeatParameter.Weapon:
                    Dialogs.Pick($"{def.name}: weapon", Srd.Weapons, x => x.name, x => x.category.ToString(), x => onChosen(x.name),
                        (body, handle) => Ui.Btn("Other weapon or group...", () =>
                        {
                            handle.Close();
                            Dialogs.Prompt(def.name, "Weapon", "", v => { if (!string.IsNullOrWhiteSpace(v)) onChosen(v.Trim()); });
                        }, "btn-flat", "menu-item").Into(body));
                    break;
                case FeatParameter.SpellSchool:
                    Dialogs.Pick($"{def.name}: school", Srd.SpellSchools, x => x, null, onChosen);
                    break;
                default:
                    Dialogs.Prompt(def.name, "Choice", "", v => { if (!string.IsNullOrWhiteSpace(v)) onChosen(v.Trim()); });
                    break;
            }
        }

        static void EditCustom(SheetScreen s, FeatEntry f, bool isNew)
        {
            string name = f.customName;
            string notes = f.notes;
            var mods = new List<Modifier>(f.modifiers);

            var buttons = new List<Dialogs.DialogButton>();
            if (!isNew) buttons.Add(new Dialogs.DialogButton("Remove", () => { s.C.feats.Remove(f); s.Changed(); }, "btn-danger-flat"));
            buttons.Add(new Dialogs.DialogButton("Cancel"));
            buttons.Add(new Dialogs.DialogButton(isNew ? "Add" : "Save", () =>
            {
                f.customName = string.IsNullOrWhiteSpace(name) ? "Custom feat" : name.Trim();
                f.notes = notes ?? "";
                f.modifiers = mods;
                if (isNew) s.C.feats.Add(f);
                s.Changed();
            }, "btn-primary"));

            Dialogs.Show(isNew ? "Custom feat" : f.customName, (body, _) =>
            {
                var n = new TextField("Name") { value = name ?? "" }.Cls("field").Into(body);
                n.RegisterValueChangedCallback(e => name = e.newValue);
                var d = new TextField("Description") { value = notes ?? "", multiline = true }.Cls("field", "field-multiline").Into(body);
                d.RegisterValueChangedCallback(e => notes = e.newValue);

                Ui.Text("Effects", "explain-heading").Into(body);
                var effectList = Ui.Div().Into(body);
                void Fill()
                {
                    effectList.Clear();
                    if (mods.Count == 0) Ui.Text("Optional: add bonuses the app should apply, e.g. +2 on Fortitude.", "hint").Into(effectList);
                    foreach (var m in mods)
                    {
                        var mod = m;
                        Ui.Btn(mod.ToString(), () => ModifierEditor.Show(mod, false, Fill, () => { mods.Remove(mod); Fill(); }), "btn-flat", "menu-item").Into(effectList);
                    }
                }
                Fill();
                Ui.Btn("+ Add effect", () =>
                {
                    var m = new Modifier(Targets.Fort, BonusType.Untyped, 2, name);
                    ModifierEditor.Show(m, true, () => { mods.Add(m); Fill(); }, null);
                }, "btn-flat", "chip").Into(body);
            }, buttons.ToArray());
        }
    }
}

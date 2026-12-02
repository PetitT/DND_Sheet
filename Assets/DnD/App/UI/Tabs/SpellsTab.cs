using System;
using System.Collections.Generic;
using DnD.Core;
using UnityEngine.UIElements;

namespace DnD.App
{
    /// <summary>Spells per day (with used counters) and the character's spell list.</summary>
    public static class SpellsTab
    {
        public static void Build(SheetScreen s, VisualElement root)
        {
            var c = s.C;
            var sheet = s.S;

            foreach (var caster in sheet.casters)
            {
                var cs = caster;
                string sub = $"caster level {cs.casterLevel}  ·  {cs.ability.ToString().ToUpperInvariant()} {sheet.Score(cs.ability)}";
                var card = Ui.Section(root, $"{cs.className} spells per day", sub);
                if (sheet.arcaneSpellFailure > 0 && (cs.classId == "wizard" || cs.classId == "sorcerer" || cs.classId == "bard"))
                    Ui.Text($"Arcane spell failure from armor: {sheet.arcaneSpellFailure}%", "warning-text").Into(card);
                foreach (var lvl in cs.levels) card.Add(SlotRow(s, cs, lvl));
                if (cs.spontaneous) Ui.Text("Spontaneous caster: cast any known spell of the level, using a slot.", "hint").Into(card);
            }

            var rest = Ui.Btn("Rest: restore all slots", () =>
            {
                c.spellSlotsUsed.Clear();
                foreach (var sp in c.spells) sp.cast = 0;
                s.Changed();
                Dialogs.Toast("Spell slots restored");
            }, "btn-flat");
            if (sheet.casters.Count > 0) rest.Into(root);

            var add = Ui.Btn("Add", () => EditSpell(s, new SpellEntry { classId = sheet.casters.Count > 0 ? sheet.casters[0].classId : "", level = 1 }, true));
            var list = Ui.Section(root, "Spell list", "known or prepared", add);
            if (c.spells.Count == 0) Ui.Text("Add the spells your character knows or has prepared.", "hint").Into(list);

            var sorted = new List<SpellEntry>(c.spells);
            sorted.Sort((a, b) => a.level != b.level ? a.level.CompareTo(b.level) : string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
            int lastLevel = -1;
            foreach (var sp in sorted)
            {
                if (sp.level != lastLevel)
                {
                    Ui.Text(sp.level == 0 ? "Level 0 (cantrips / orisons)" : $"Level {sp.level}", "explain-heading").Into(list);
                    lastLevel = sp.level;
                }
                list.Add(SpellRow(s, sp));
            }
        }

        static VisualElement SlotRow(SheetScreen s, CasterInfo caster, SpellLevelInfo lvl)
        {
            var row = Ui.Row("slot-row");
            var info = Ui.Div("slot-info").Into(row);
            Ui.Text($"Level {lvl.level}", "slot-level").Into(info);
            string detail = $"DC {lvl.saveDc}";
            if (lvl.bonusSlots > 0) detail += $"  ·  +{lvl.bonusSlots} bonus";
            if (lvl.domainSlots > 0) detail += "  ·  +1 domain";
            if (lvl.abilityTooLow) detail = $"needs {caster.ability.ToString().ToUpperInvariant()} {10 + lvl.level}";
            Ui.Text(detail, "slot-detail").Into(info);

            int total = lvl.Total;
            var pips = Ui.Row("pips").Into(row);
            for (int i = 0; i < total; i++)
            {
                int index = i;
                var pip = Ui.Div("pip", "tappable").Into(pips);
                pip.EnableInClassList("pip-used", i < lvl.used);
                // Tap a pip to mark slots up to it as used, or tap the last used one to free it.
                pip.RegisterCallback<ClickEvent>(_ => SetUsed(s, caster.classId, lvl.level, index < lvl.used && index == lvl.used - 1 ? index : index + 1));
            }
            if (total == 0) Ui.Text("—", "slot-detail").Into(pips);
            Ui.Text($"{Math.Max(0, total - lvl.used)} left", "slot-left").Into(row);
            return row;
        }

        static void SetUsed(SheetScreen s, string classId, int level, int used)
        {
            var entry = s.C.spellSlotsUsed.Find(u => u.classId == classId && u.level == level);
            if (entry == null)
            {
                entry = new SlotUsage { classId = classId, level = level };
                s.C.spellSlotsUsed.Add(entry);
            }
            entry.used = Math.Max(0, used);
            s.Changed();
        }

        static VisualElement SpellRow(SheetScreen s, SpellEntry sp)
        {
            var row = Ui.Row("spell-row");
            var info = Ui.Div("spell-info", "tappable").Into(row);
            Ui.Text(sp.name, "spell-name").Into(info);
            var cls = Srd.FindClass(sp.classId);
            string detail = cls != null ? cls.name : "";
            if (!string.IsNullOrEmpty(sp.notes)) detail += (detail.Length > 0 ? "  ·  " : "") + sp.notes;
            if (detail.Length > 0) Ui.Text(detail, "spell-detail").Into(info);
            info.RegisterCallback<ClickEvent>(_ => EditSpell(s, sp, false));

            bool prepares = cls?.spellcasting != null && !cls.spellcasting.spontaneous;
            if (prepares && sp.prepared > 0)
            {
                Ui.Text($"{sp.prepared - sp.cast}/{sp.prepared} left", "slot-left").Into(row);
                var cast = Ui.Btn("Cast", () => { sp.cast = Math.Min(sp.prepared, sp.cast + 1); s.Changed(); }, "btn-small").Into(row);
                cast.SetEnabled(sp.cast < sp.prepared);
            }
            return row;
        }

        static void EditSpell(SheetScreen s, SpellEntry sp, bool isNew)
        {
            var casterIds = new List<string> { "" };
            var casterNames = new List<string> { "Other" };
            foreach (var cl in Srd.Classes)
            {
                if (cl.spellcasting == null) continue;
                casterIds.Add(cl.id);
                casterNames.Add(cl.name);
            }
            string name = sp.name;
            string notes = sp.notes;
            int level = sp.level;
            int prepared = sp.prepared;
            int clsIndex = Math.Max(0, casterIds.IndexOf(sp.classId ?? ""));

            var buttons = new List<Dialogs.DialogButton>();
            if (!isNew) buttons.Add(new Dialogs.DialogButton("Delete", () => { s.C.spells.Remove(sp); s.Changed(); }, "btn-danger-flat"));
            buttons.Add(new Dialogs.DialogButton("Cancel"));
            buttons.Add(new Dialogs.DialogButton(isNew ? "Add" : "Save", () =>
            {
                if (string.IsNullOrWhiteSpace(name)) return;
                sp.name = name.Trim();
                sp.notes = notes ?? "";
                sp.level = Math.Max(0, Math.Min(9, level));
                sp.classId = casterIds[clsIndex];
                sp.prepared = Math.Max(0, prepared);
                sp.cast = Math.Min(sp.cast, sp.prepared);
                if (isNew) s.C.spells.Add(sp);
                s.Changed();
            }, "btn-primary"));

            Dialogs.Show(isNew ? "Add spell" : sp.name, (body, _) =>
            {
                var n = new TextField("Name") { value = name ?? "" }.Cls("field").Into(body);
                n.RegisterValueChangedCallback(e => name = e.newValue);
                Ui.Dropdown("Class", casterNames, clsIndex, i => clsIndex = i).Into(body);
                var row = Ui.Row("field-row").Into(body);
                var l = Ui.IntField("Level", level, v => level = v).Into(row);
                l.isDelayed = false;
                var p = Ui.IntField("Prepared", prepared, v => prepared = v).Into(row);
                p.isDelayed = false;
                var d = new TextField("Notes") { value = notes ?? "", multiline = true }.Cls("field", "field-multiline").Into(body);
                d.RegisterValueChangedCallback(e => notes = e.newValue);
                Ui.Text("Spell descriptions aren't included; jot down range, duration or save in the notes.", "hint").Into(body);
            }, buttons.ToArray());
        }
    }
}

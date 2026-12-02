using System;
using DnD.Core;
using UnityEngine.UIElements;

namespace DnD.App
{
    /// <summary>Skill totals with rank steppers. Cross-class ranks go up in half ranks.</summary>
    public static class SkillsTab
    {
        static bool onlyWithRanks;

        public static void Build(SheetScreen s, VisualElement root)
        {
            var sheet = s.S;
            var c = s.C;

            var summary = Ui.Card(root);
            var row = Ui.Row("stat-row").Into(summary);
            int left = sheet.skillPointsTotal - (int)Math.Ceiling(sheet.skillPointsSpent);
            row.Add(Ui.StatBox("Points left", left.ToString(), null, left < 0 ? "stat-bad" : left > 0 ? "stat-accent" : null));
            row.Add(Ui.StatBox("Spent", $"{sheet.skillPointsSpent:0.#} / {sheet.skillPointsTotal}", null));
            row.Add(Ui.StatBox("Max ranks", $"{sheet.maxClassSkillRanks} / {sheet.maxCrossClassRanks:0.#}", null));
            var legend = Ui.Row("skill-legend").Into(summary);
            Ui.Div("class-mark", "class-mark-on").Into(legend);
            Ui.Text("class skill: 1 point per rank", "hint").Into(legend);
            legend = Ui.Row("skill-legend").Into(summary);
            Ui.Div("class-mark").Into(legend);
            Ui.Text("cross-class: 2 points per rank, max half", "hint").Into(legend);
            Ui.Text("Tap a skill to see its bonuses.", "hint").Into(summary);
            Ui.Toggle("Only skills with ranks", onlyWithRanks, v => { onlyWithRanks = v; s.Changed(); }).Into(summary);

            var list = Ui.Card(root, "skill-list");
            foreach (var r in sheet.skills)
            {
                if (onlyWithRanks && r.ranks <= 0) continue;
                list.Add(SkillRow(s, r));
            }

            var add = Ui.Section(root, "Add a specialty");
            var buttons = Ui.Row("chip-row").Into(add);
            foreach (var id in new[] { "craft", "perform", "profession" })
            {
                var def = Srd.FindSkill(id);
                Ui.Btn("+ " + def.name, () => Dialogs.Prompt($"New {def.name} skill", "Specialty", "", sub =>
                {
                    sub = sub?.Trim();
                    if (string.IsNullOrEmpty(sub)) return;
                    // Reuse an unnamed placeholder entry if there is one.
                    var blank = c.skills.Find(x => x.skillId == id && string.IsNullOrEmpty(x.subtype));
                    if (blank != null) blank.subtype = sub;
                    else c.skills.Add(new SkillRank(id, 0, sub));
                    s.Changed();
                }), "btn-flat", "chip").Into(buttons);
            }
        }

        static VisualElement SkillRow(SheetScreen s, SkillResult r)
        {
            var row = Ui.Row("skill-row");
            row.EnableInClassList("skill-unusable", !r.usable);

            var info = Ui.Div("skill-info", "tappable").Into(row);
            var nameRow = Ui.Row().Into(info);
            Ui.Div("class-mark").Into(nameRow).EnableInClassList("class-mark-on", r.classSkill);
            Ui.Text(r.DisplayName, "skill-name").Into(nameRow);
            string detail = r.def.ability == Ability.None ? "no ability" : r.def.ability.ToString().ToUpperInvariant();
            if (r.def.trainedOnly) detail += "  ·  trained only";
            if (r.def.armorCheck > 0) detail += "  ·  armor penalty";
            Ui.Text(detail, "skill-detail").Into(info);
            info.RegisterCallback<ClickEvent>(_ => ShowDetails(s, r));

            float step = r.classSkill ? 1f : 0.5f;
            string ranks = r.ranks % 1 == 0 ? r.ranks.ToString("0") : r.ranks.ToString("0.0");
            row.Add(Ui.Stepper(ranks,
                () => SetRanks(s, r, r.ranks - step),
                () => SetRanks(s, r, r.ranks + step),
                r.ranks > 0, r.ranks + step <= r.maxRanks));

            var total = Ui.Text(r.def.id == "speak_language" ? "" : Ui.Signed(r.Total), "skill-total").Into(row);
            total.AddToClassList("tappable");
            total.RegisterCallback<ClickEvent>(_ => Dialogs.Explain(r.DisplayName, Ui.Signed(r.Total), r.stat));
            return row;
        }

        static void SetRanks(SheetScreen s, SkillResult r, float ranks)
        {
            ranks = Math.Max(0, (float)Math.Round(ranks * 2) / 2f);
            var entry = r.entry;
            if (entry == null)
            {
                entry = new SkillRank(r.def.id, 0, r.subtype);
                s.C.skills.Add(entry);
            }
            entry.ranks = ranks;
            // Plain skills at 0 ranks don't need an entry; named specialties keep theirs.
            if (ranks == 0 && string.IsNullOrEmpty(entry.subtype)) s.C.skills.Remove(entry);
            s.Changed();
        }

        static void ShowDetails(SheetScreen s, SkillResult r)
        {
            var buttons = new System.Collections.Generic.List<Dialogs.DialogButton>();
            if (r.def.hasSubtype && r.entry != null)
            {
                buttons.Add(new Dialogs.DialogButton("Remove", () =>
                {
                    s.C.skills.Remove(r.entry);
                    s.Changed();
                }, "btn-danger-flat"));
                buttons.Add(new Dialogs.DialogButton("Rename", () =>
                    Dialogs.Prompt("Rename", "Specialty", r.entry.subtype, v =>
                    {
                        r.entry.subtype = v?.Trim() ?? "";
                        s.Changed();
                    }), "btn-flat"));
            }
            buttons.Add(new Dialogs.DialogButton("Close", null, "btn-primary"));

            Dialogs.Show($"{r.DisplayName}  {Ui.Signed(r.Total)}", (body, _) =>
            {
                if (!r.usable) Ui.Text("Trained only: needs at least 1 rank to use.", "warning-text").Into(body);
                Ui.Text(r.classSkill ? "Class skill" : "Cross-class skill", "hint").Into(body);
                foreach (var p in r.stat.parts)
                {
                    var row = Ui.Row("explain-row").Into(body);
                    Ui.Text(p.label, "explain-label").Into(row);
                    Ui.Text(Ui.Signed(p.value), "explain-value").Into(row);
                }
            }, buttons.ToArray());
        }
    }
}

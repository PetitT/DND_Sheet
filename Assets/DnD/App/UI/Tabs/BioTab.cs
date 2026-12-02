using System;
using System.Collections.Generic;
using DnD.Core;
using UnityEngine.UIElements;

namespace DnD.App
{
    /// <summary>Identity, classes and levels, experience, ability scores, hit dice and notes.</summary>
    public static class BioTab
    {
        static readonly List<string> ProgressionNames = new List<string> { "Poor", "Average", "Good" };

        public static void Build(SheetScreen s, VisualElement root)
        {
            var c = s.C;
            var sheet = s.S;

            var who = Ui.Section(root, "Character");
            Ui.Field("Name", c.name, v => { c.name = v; s.Changed(); }).Into(who);
            Ui.Field("Player", c.player, v => { c.player = v; s.Changed(); }).Into(who);
            Ui.Dropdown("Race", Ui.Names(Srd.Races, r => r.name), Math.Max(0, Ui.IndexOf(Srd.Races, r => r.id == c.raceId)),
                i => { c.raceId = Srd.Races[i].id; s.Changed(); }).Into(who);
            Ui.Dropdown("Alignment", new List<string>(Srd.Alignments), Math.Max(0, Array.IndexOf(Srd.Alignments, c.alignment)),
                i => { c.alignment = Srd.Alignments[i]; s.Changed(); }).Into(who);
            Ui.Field("Deity", c.deity, v => { c.deity = v; s.Changed(); }).Into(who);
            var row = Ui.Row("field-row").Into(who);
            Ui.Field("Gender", c.gender, v => { c.gender = v; s.Changed(); }).Into(row);
            Ui.IntField("Age", c.age, v => { c.age = Math.Max(0, v); s.Changed(); }).Into(row);
            row = Ui.Row("field-row").Into(who);
            Ui.Field("Height", c.height, v => { c.height = v; s.Changed(); }).Into(row);
            Ui.Field("Weight", c.weight, v => { c.weight = v; s.Changed(); }).Into(row);
            Ui.Field("Languages", c.languages, v => { c.languages = v; s.Changed(); }).Into(who);

            BuildLevels(s, root);
            BuildAbilities(s, root);

            var hp = Ui.Section(root, "Hit dice");
            Ui.Text("Leave at 0 to use maximum hit points at 1st level and the average (rounded up) after. Enter the total of your hit dice rolls (without Constitution) to use rolled hit points.", "hint").Into(hp);
            Ui.IntField("Rolled total", c.hitDiceRolledTotal, v => { c.hitDiceRolledTotal = Math.Max(0, v); s.Changed(); }).Into(hp);
            Ui.Text($"Max HP: {sheet.maxHp.Total}", "hint").Into(hp);

            var notes = Ui.Section(root, "Notes");
            Ui.Field(null, c.notes, v => { c.notes = v; s.Changed(); }, multiline: true).Into(notes).AddToClassList("notes-field");
        }

        static void BuildLevels(SheetScreen s, VisualElement root)
        {
            var c = s.C;
            var sheet = s.S;
            var add = Ui.Btn("Add class", () => AddClass(s));
            var card = Ui.Section(root, "Classes & level", $"level {sheet.level}", add);

            for (int i = 0; i < c.classes.Count; i++)
            {
                var cl = c.classes[i];
                var info = ClassInfo.From(cl);
                var row = Ui.Row("class-row").Into(card);
                var name = Ui.Div("class-info").Into(row);
                Ui.Text(info.name, "class-name").Into(name);
                Ui.Text($"d{info.hitDie}  ·  {info.skillPoints} skill pts/level{(i == 0 ? "  ·  1st level" : "")}", "class-detail").Into(name);
                if (info.def == null)
                {
                    name.AddToClassList("tappable");
                    name.RegisterCallback<ClickEvent>(_ => EditCustomClass(s, cl, false));
                }
                row.Add(Ui.Stepper(cl.levels.ToString(),
                    () =>
                    {
                        if (cl.levels > 1) cl.levels--;
                        else if (c.classes.Count > 1) { c.classes.Remove(cl); }
                        s.Changed();
                    },
                    () => { cl.levels++; s.Changed(); },
                    cl.levels > 1 || c.classes.Count > 1, sheet.level < 40));
            }

            var xpRow = Ui.Row("field-row").Into(card);
            Ui.IntField("Experience", c.experience, v => { c.experience = Math.Max(0, v); s.Changed(); }).Into(xpRow);
            var xpInfo = Ui.Div("labeled").Into(xpRow);
            Ui.Text("Next level at", "labeled-caption").Into(xpInfo);
            Ui.Text($"{sheet.nextLevelXp:N0}", "xp-next").Into(xpInfo);
            if (c.experience >= sheet.nextLevelXp)
                Ui.Text("Enough experience to level up: raise a class with +.", "good-text").Into(card);
            Ui.Btn("Add XP", () => Dialogs.Prompt("Add experience", "XP gained", "", v =>
            {
                if (int.TryParse(v?.Trim(), out var xp)) { c.experience = Math.Max(0, c.experience + xp); s.Changed(); }
            }), "btn-flat", "btn-small").Into(card);
        }

        static void AddClass(SheetScreen s)
        {
            var c = s.C;
            Dialogs.Pick("Add class", Srd.Classes, x => x.name, x => $"d{x.hitDie}  ·  {x.skillPoints} skill points", def =>
            {
                var existing = c.classes.Find(x => x.classId == def.id);
                if (existing != null) existing.levels++;
                else c.classes.Add(new ClassLevel(def.id, 1));
                s.Changed();
            }, (body, handle) => Ui.Btn("Custom class (prestige, NPC...)", () =>
            {
                handle.Close();
                EditCustomClass(s, new ClassLevel(Srd.CustomClassId, 1) { customName = "Prestige class" }, true);
            }, "btn-flat", "menu-item").Into(body));
        }

        static void EditCustomClass(SheetScreen s, ClassLevel cl, bool isNew)
        {
            // Edit a copy so Cancel leaves the class untouched.
            var edit = new ClassLevel(cl.classId, cl.levels)
            {
                customName = cl.customName, customHitDie = cl.customHitDie, customBab = cl.customBab,
                customFortGood = cl.customFortGood, customRefGood = cl.customRefGood, customWillGood = cl.customWillGood,
                customSkillPoints = cl.customSkillPoints, customClassSkills = new List<string>(cl.customClassSkills ?? new List<string>()),
            };
            var buttons = new List<Dialogs.DialogButton>();
            if (!isNew && s.C.classes.Count > 1)
                buttons.Add(new Dialogs.DialogButton("Remove", () => { s.C.classes.Remove(cl); s.Changed(); }, "btn-danger-flat"));
            buttons.Add(new Dialogs.DialogButton("Cancel"));
            buttons.Add(new Dialogs.DialogButton(isNew ? "Add" : "Save", () =>
            {
                cl.customName = string.IsNullOrWhiteSpace(edit.customName) ? "Custom class" : edit.customName.Trim();
                cl.customHitDie = Math.Max(1, edit.customHitDie);
                cl.customBab = edit.customBab;
                cl.customFortGood = edit.customFortGood;
                cl.customRefGood = edit.customRefGood;
                cl.customWillGood = edit.customWillGood;
                cl.customSkillPoints = Math.Max(0, edit.customSkillPoints);
                cl.customClassSkills = edit.customClassSkills;
                if (isNew) s.C.classes.Add(cl);
                s.Changed();
            }, "btn-primary"));

            Dialogs.Show(isNew ? "Custom class" : cl.customName, (body, _) =>
            {
                Ui.Field("Name", edit.customName, v => edit.customName = v).Into(body);
                var row = Ui.Row("field-row").Into(body);
                Ui.IntField("Hit die (d?)", edit.customHitDie, v => edit.customHitDie = v).Into(row);
                Ui.IntField("Skill points", edit.customSkillPoints, v => edit.customSkillPoints = v).Into(row);
                Ui.Dropdown("Base attack", ProgressionNames, (int)edit.customBab, i => edit.customBab = (Progression)i).Into(body);
                Ui.Toggle("Good Fortitude", edit.customFortGood, v => edit.customFortGood = v).Into(body);
                Ui.Toggle("Good Reflex", edit.customRefGood, v => edit.customRefGood = v).Into(body);
                Ui.Toggle("Good Will", edit.customWillGood, v => edit.customWillGood = v).Into(body);

                Ui.Text("Class skills", "explain-heading").Into(body);
                var skills = Ui.Div("skill-checks").Into(body);
                foreach (var skill in Srd.Skills)
                {
                    var id = skill.id;
                    Ui.Toggle(skill.name, edit.customClassSkills.Contains(id), v =>
                    {
                        if (v && !edit.customClassSkills.Contains(id)) edit.customClassSkills.Add(id);
                        if (!v) edit.customClassSkills.Remove(id);
                    }).Into(skills);
                }
            }, buttons.ToArray());
        }

        static void BuildAbilities(SheetScreen s, VisualElement root)
        {
            var c = s.C;
            var sheet = s.S;
            string sub = sheet.abilityIncreasesAvailable > 0
                ? $"level increases used {sheet.abilityIncreasesUsed} of {sheet.abilityIncreasesAvailable}"
                : "rolled or point-buy scores";
            var card = Ui.Section(root, "Ability scores", sub);
            var header = Ui.Row("ability-edit-header").Into(card);
            Ui.Text("", "ability-edit-name").Into(header);
            Ui.Text("Base", "ability-edit-caption").Into(header);
            Ui.Text("Level +", "ability-edit-caption").Into(header);
            Ui.Text("Total", "ability-edit-total-caption").Into(header);

            for (int i = 0; i < 6; i++)
            {
                int index = i;
                var a = (Ability)i;
                var row = Ui.Row("ability-edit-row").Into(card);
                Ui.Text(CharacterCalculator.AbilityName(a), "ability-edit-name").Into(row);
                row.Add(Ui.Stepper(c.abilityBase[index].ToString(),
                    () => { c.abilityBase[index] = Math.Max(1, c.abilityBase[index] - 1); s.Changed(); },
                    () => { c.abilityBase[index] = Math.Min(50, c.abilityBase[index] + 1); s.Changed(); },
                    c.abilityBase[index] > 1));
                row.Add(Ui.Stepper(c.abilityIncreases[index].ToString(),
                    () => { c.abilityIncreases[index] = Math.Max(0, c.abilityIncreases[index] - 1); s.Changed(); },
                    () => { c.abilityIncreases[index]++; s.Changed(); },
                    c.abilityIncreases[index] > 0, sheet.abilityIncreasesUsed < sheet.abilityIncreasesAvailable));
                Ui.Text($"{sheet.Score(a)} ({Ui.Signed(sheet.Mod(a))})", "ability-edit-total").Into(row);
            }
            int adj = 0;
            foreach (var v in sheet.race.abilityAdjustments) adj += Math.Abs(v);
            if (adj > 0) Ui.Text($"Totals include {sheet.race.name} racial adjustments and any item or effect bonuses.", "hint").Into(card);

            int cost = PointBuyCost(c.abilityBase);
            Ui.Text(cost >= 0 ? $"Point-buy cost of base scores: {cost} (standard campaign: 25)" : "Base scores are outside the 8-18 point-buy range.", "hint").Into(card);
        }

        /// <summary>DMG point buy: 8 costs 0 ... 18 costs 16. Returns -1 if a score is outside 8-18.</summary>
        public static int PointBuyCost(int[] scores)
        {
            int[] cost = { 0, 1, 2, 3, 4, 5, 6, 8, 10, 13, 16 };
            int total = 0;
            foreach (var sc in scores)
            {
                if (sc < 8 || sc > 18) return -1;
                total += cost[sc - 8];
            }
            return total;
        }
    }
}

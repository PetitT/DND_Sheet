using System;
using DnD.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace DnD.App
{
    /// <summary>Hit points, abilities, defenses, saves, attacks and active effects.</summary>
    public static class StatsTab
    {
        static readonly string[] AbilityShort = { "STR", "DEX", "CON", "INT", "WIS", "CHA" };

        public static void Build(SheetScreen s, VisualElement root)
        {
            var c = s.C;
            var sheet = s.S;

            if (sheet.warnings.Count > 0)
            {
                var warn = Ui.Card(root, "warning-card");
                foreach (var w in sheet.warnings) Ui.Text(w, "warning-text").Into(warn);
            }

            BuildHitPoints(s, root);

            var abilities = Ui.Section(root, "Abilities", "tap to edit");
            var grid = Ui.Row("ability-grid").Into(abilities);
            for (int i = 0; i < 6; i++)
            {
                var a = (Ability)i;
                var box = Ui.StatBox(AbilityShort[i], sheet.Score(a).ToString(), null, "ability-box").Into(grid);
                Ui.Text(Ui.Signed(sheet.Mod(a)), "ability-mod").Into(box);
                int temp = c.abilityTemp[i];
                if (temp != 0) Ui.Text($"{c.abilityScores[i]} {Ui.Signed(temp)} temp", "ability-temp").Into(box);
                box.EnableInClassList("ability-has-temp", temp != 0);
                box.AddToClassList("tappable");
                box.RegisterCallback<ClickEvent>(_ => EditAbility(s, a));
            }

            var defense = Ui.Section(root, "Defense");
            var row = Ui.Row("stat-row").Into(defense);
            row.Add(Ui.StatBox("AC", sheet.ac.Total.ToString(), sheet.ac, "stat-primary"));
            row.Add(Ui.StatBox("Touch", sheet.touchAc.Total.ToString(), sheet.touchAc));
            row.Add(Ui.StatBox("Flat-footed", sheet.flatFootedAc.Total.ToString(), sheet.flatFootedAc));
            row = Ui.Row("stat-row").Into(defense);
            row.Add(Ui.StatBox("Fort", Ui.Signed(sheet.fortitude.Total), sheet.fortitude));
            row.Add(Ui.StatBox("Reflex", Ui.Signed(sheet.reflex.Total), sheet.reflex));
            row.Add(Ui.StatBox("Will", Ui.Signed(sheet.will.Total), sheet.will));

            var offense = Ui.Section(root, "Combat");
            row = Ui.Row("stat-row").Into(offense);
            row.Add(Ui.StatBox("Initiative", Ui.Signed(sheet.initiative.Total), sheet.initiative));
            row.Add(Ui.StatBox("Base attack", sheet.IterativeText(sheet.baseAttack.Total), sheet.baseAttack));
            row.Add(Ui.StatBox("Speed", $"{sheet.speed.Total} ft", sheet.speed));
            row = Ui.Row("stat-row").Into(offense);
            row.Add(Ui.StatBox("Melee", Ui.Signed(sheet.meleeAttack.Total), sheet.meleeAttack));
            row.Add(Ui.StatBox("Ranged", Ui.Signed(sheet.rangedAttack.Total), sheet.rangedAttack));
            row.Add(Ui.StatBox("Grapple", Ui.Signed(sheet.grapple.Total), sheet.grapple));

            var attacks = Ui.Section(root, "Attacks", "equip weapons on the Gear tab");
            foreach (var atk in sheet.attacks) attacks.Add(AttackRow(atk));

            BuildEffects(s, root);
        }

        static void BuildHitPoints(SheetScreen s, VisualElement root)
        {
            var c = s.C;
            var sheet = s.S;
            int max = sheet.MaxHp;
            int current = sheet.CurrentHp;
            bool set = max > 0 || c.currentHp != 0;

            var card = Ui.Section(root, "Hit points", set ? StatusText(c.currentHp, c.nonlethalDamage) : "tap the numbers to write your hit points");
            var top = Ui.Row("hp-top").Into(card);
            var big = Ui.Div("hp-big", "tappable").Into(top);
            Ui.Text(current.ToString(), "hp-current").Into(big).EnableInClassList("hp-low", set && current <= max / 4);
            Ui.Text($"/ {max}", "hp-max").Into(big);
            big.RegisterCallback<ClickEvent>(_ => EditHitPoints(s));
            top.Add(Ui.Spacer());

            var buttons = Ui.Div("hp-buttons").Into(top);
            Ui.Btn("Damage", () => AskAmount("Take damage", "Damage", n =>
            {
                // Temporary hit points are lost first.
                int fromTemp = Math.Min(c.temporaryHp, n);
                c.temporaryHp -= fromTemp;
                c.currentHp -= n - fromTemp;
                s.Changed();
            }), "btn-danger").Into(buttons);
            Ui.Btn("Heal", () => AskAmount("Heal", "Heal", n =>
            {
                c.currentHp = c.maxHp > 0 ? Math.Min(c.maxHp, c.currentHp + n) : c.currentHp + n;
                c.nonlethalDamage = Math.Max(0, c.nonlethalDamage - n);
                s.Changed();
            }), "btn-good").Into(buttons);

            var bar = Ui.Div("hp-track", "hp-track-big").Into(card);
            var fill = Ui.Div("hp-fill").Into(bar);
            float pct = max <= 0 ? 0 : Mathf.Clamp01((float)current / max);
            fill.style.width = Length.Percent(pct * 100f);
            fill.EnableInClassList("hp-low", pct <= 0.25f);

            var quick = Ui.Row("hp-quick").Into(card);
            Labeled(quick, "Temp HP", Ui.Stepper(c.temporaryHp.ToString(),
                () => { c.temporaryHp = Math.Max(0, c.temporaryHp - 1); s.Changed(); },
                () => { c.temporaryHp++; s.Changed(); }, c.temporaryHp > 0));
            Labeled(quick, "Nonlethal", Ui.Stepper(c.nonlethalDamage.ToString(),
                () => { c.nonlethalDamage = Math.Max(0, c.nonlethalDamage - 1); s.Changed(); },
                () => { c.nonlethalDamage++; s.Changed(); }, c.nonlethalDamage > 0));
            if (c.currentHp < c.maxHp || c.nonlethalDamage > 0 || c.temporaryHp > 0)
            {
                Ui.Btn("Full rest", () =>
                {
                    c.currentHp = c.maxHp;
                    c.nonlethalDamage = 0;
                    c.temporaryHp = 0;
                    s.Changed();
                }, "btn-flat", "btn-small").Into(card);
            }
        }

        /// <summary>Lets the player write current and max hit points directly.</summary>
        public static void EditHitPoints(SheetScreen s)
        {
            var c = s.C;
            int max = c.maxHp, current = c.currentHp;
            Dialogs.Show("Hit points", (body, _) =>
            {
                var row = Ui.Row("field-row").Into(body);
                var cur = Ui.IntField("Current HP", current, v => current = v).Into(row);
                cur.isDelayed = false;
                cur.keyboardType = TouchScreenKeyboardType.NumbersAndPunctuation;
                var mx = Ui.IntField("Max HP", max, v => max = Math.Max(0, v)).Into(row);
                mx.isDelayed = false;
                Ui.Text("Write them as on your sheet; temporary hit points are tracked separately.", "hint").Into(body);
            },
            new Dialogs.DialogButton("Cancel"),
            new Dialogs.DialogButton("Save", () =>
            {
                c.maxHp = max;
                c.currentHp = current;
                s.Changed();
            }, "btn-primary"));
        }

        /// <summary>Lets the player write an ability's current score and a temporary bonus or penalty.</summary>
        public static void EditAbility(SheetScreen s, Ability a)
        {
            var c = s.C;
            int i = (int)a;
            int score = c.abilityScores[i], temp = c.abilityTemp[i];
            Dialogs.Show(CharacterCalculator.AbilityName(a), (body, _) =>
            {
                var row = Ui.Row("field-row").Into(body);
                var sc = Ui.IntField("Current", score, v => score = v).Into(row);
                sc.isDelayed = false;
                var tp = Ui.IntField("Temporary", temp, v => temp = v).Into(row);
                tp.isDelayed = false;
                tp.keyboardType = TouchScreenKeyboardType.NumbersAndPunctuation;
                Ui.Text("Temporary is a bonus or penalty (e.g. +4 Bull's Strength, -2 ability damage). Use a minus sign for penalties.", "hint").Into(body);
            },
            new Dialogs.DialogButton("Cancel"),
            new Dialogs.DialogButton("Save", () =>
            {
                c.abilityScores[i] = Math.Max(0, score);
                c.abilityTemp[i] = temp;
                s.Changed();
            }, "btn-primary"));
        }

        static void Labeled(VisualElement parent, string label, VisualElement control)
        {
            var box = Ui.Div("labeled").Into(parent);
            Ui.Text(label, "labeled-caption").Into(box);
            box.Add(control);
        }

        static string StatusText(int hp, int nonlethal)
        {
            if (hp <= -10) return "Dead";
            if (hp < 0) return "Dying";
            if (hp == 0) return "Disabled";
            if (nonlethal > 0 && nonlethal > hp) return "Unconscious (nonlethal)";
            if (nonlethal > 0 && nonlethal == hp) return "Staggered";
            return null;
        }

        static void AskAmount(string title, string verb, Action<int> apply)
        {
            int amount = 0;
            Dialogs.Show(title, (body, handle) =>
            {
                var field = Ui.IntField("Amount", 0, v => amount = Math.Max(0, v)).Into(body);
                field.isDelayed = false;
                field.schedule.Execute(() => field.Focus()).StartingIn(50);
                var quick = Ui.Row("quick-amounts").Into(body);
                foreach (var n in new[] { 1, 2, 5, 10 })
                {
                    int value = n;
                    Ui.Btn(value.ToString(), () => { handle.Close(); apply(value); }, "btn-flat", "chip").Into(quick);
                }
            },
            new Dialogs.DialogButton("Cancel"),
            new Dialogs.DialogButton(verb, () => { if (amount > 0) apply(amount); }, "btn-primary"));
        }

        static VisualElement AttackRow(AttackLine atk)
        {
            var row = Ui.Row("attack-row", "tappable");
            var left = Ui.Div("attack-info").Into(row);
            Ui.Text(atk.name, "attack-name").Into(left);
            string detail = $"{atk.critical}";
            if (atk.range > 0) detail += $"  ·  {atk.range} ft";
            if (!string.IsNullOrEmpty(atk.damageType)) detail += $"  ·  {atk.damageType}";
            Ui.Text(detail, "attack-detail").Into(left);
            var right = Ui.Div("attack-numbers").Into(row);
            Ui.Text(atk.attackText, "attack-bonus").Into(right);
            Ui.Text(atk.damageText, "attack-damage").Into(right);
            row.RegisterCallback<ClickEvent>(_ => Dialogs.Show(atk.name, (body, __) =>
            {
                Ui.Text("Attack", "explain-heading").Into(body);
                foreach (var p in atk.attack.parts) ExplainRow(body, p);
                Ui.Text("Damage", "explain-heading").Into(body);
                if (atk.damageBonus.parts.Count == 0) Ui.Text("No damage bonus", "hint").Into(body);
                foreach (var p in atk.damageBonus.parts) ExplainRow(body, p);
            }, new Dialogs.DialogButton("Close", null, "btn-primary")));
            return row;
        }

        static void ExplainRow(VisualElement body, StatPart p)
        {
            var r = Ui.Row("explain-row").Into(body);
            Ui.Text(p.label, "explain-label").Into(r);
            Ui.Text(Ui.Signed(p.value), "explain-value").Into(r);
        }

        static void BuildEffects(SheetScreen s, VisualElement root)
        {
            var c = s.C;
            var add = Ui.Btn("Add", () =>
            {
                var m = new Modifier(Targets.AC, BonusType.Untyped, 1, "");
                ModifierEditor.Show(m, true, () => { c.customModifiers.Add(m); s.Changed(); }, null);
            });
            var card = Ui.Section(root, "Effects & conditions", "spells, buffs, penalties", add);
            if (c.customModifiers.Count == 0)
            {
                Ui.Text("Add effects like Bless (+1 morale on attacks) or ability damage. Toggle them on and off during play.", "hint").Into(card);
            }
            foreach (var m in c.customModifiers)
            {
                var mod = m;
                var row = Ui.Row("effect-row").Into(card);
                var toggle = Ui.Toggle("", mod.active, v => { mod.active = v; s.Changed(); }).Into(row);
                toggle.AddToClassList("effect-toggle");
                var info = Ui.Div("effect-info", "tappable").Into(row);
                Ui.Text(string.IsNullOrEmpty(mod.source) ? "Effect" : mod.source, "effect-name").Into(info);
                Ui.Text(mod.ToString(), "effect-detail").Into(info);
                info.RegisterCallback<ClickEvent>(_ => ModifierEditor.Show(mod, false, s.Changed, () =>
                {
                    c.customModifiers.Remove(mod);
                    s.Changed();
                }));
                row.EnableInClassList("effect-off", !mod.active);
            }
        }
    }
}

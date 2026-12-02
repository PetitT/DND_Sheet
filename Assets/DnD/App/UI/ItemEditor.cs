using System;
using System.Collections.Generic;
using DnD.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace DnD.App
{
    /// <summary>Edits a copy of an item; Save writes it back, Cancel discards.</summary>
    public static class ItemEditor
    {
        static readonly List<string> KindNames = new List<string> { "Gear", "Weapon", "Armor", "Shield", "Magic item", "Consumable" };
        static readonly List<string> UseNames = new List<string> { "Light", "One-handed", "Two-handed", "Ranged", "Unarmed" };
        static readonly List<string> ArmorNames = new List<string> { "None", "Light", "Medium", "Heavy", "Shield" };

        public static void Show(SheetScreen s, InventoryItem original, bool isNew = false)
        {
            var item = JsonUtility.FromJson<InventoryItem>(JsonUtility.ToJson(original));
            item.modifiers ??= new List<Modifier>();

            var buttons = new List<Dialogs.DialogButton>();
            if (!isNew)
            {
                buttons.Add(new Dialogs.DialogButton("Delete", () => Dialogs.Confirm("Delete item?", $"Remove {original.name}?", "Delete", () =>
                {
                    s.C.inventory.Remove(original);
                    s.Changed();
                }, destructive: true), "btn-danger-flat"));
            }
            buttons.Add(new Dialogs.DialogButton("Cancel"));
            buttons.Add(new Dialogs.DialogButton(isNew ? "Add" : "Save", () =>
            {
                item.quantity = Math.Max(0, item.quantity);
                if (isNew)
                {
                    s.C.inventory.Add(item);
                }
                else
                {
                    int index = s.C.inventory.IndexOf(original);
                    if (index >= 0) s.C.inventory[index] = item;
                }
                if (item.equipped) GearTab.SetEquipped(s.C, item, true);
                s.Changed();
            }, "btn-primary"));

            Dialogs.Show(isNew ? "New item" : "Edit item", (body, _) => Fill(body, item), buttons.ToArray());
        }

        static void Fill(VisualElement body, InventoryItem item)
        {
            body.Clear();
            Ui.Field("Name", item.name, v => item.name = v).Into(body);
            Ui.Dropdown("Type", KindNames, (int)item.kind, i =>
            {
                item.kind = (ItemKind)i;
                if (item.kind == ItemKind.Shield) item.armorCategory = ArmorCategory.Shield;
                if (item.kind == ItemKind.Armor && (item.armorCategory == ArmorCategory.None || item.armorCategory == ArmorCategory.Shield))
                    item.armorCategory = ArmorCategory.Light;
                if (!GearTab.CanEquip(item)) item.equipped = false;
                // Show the fields for the new type.
                body.schedule.Execute(() => Fill(body, item));
            }).Into(body);

            var row = Ui.Row("field-row").Into(body);
            Ui.IntField("Qty", item.quantity, v => item.quantity = v).Into(row);
            Ui.FloatField("Weight (lb)", item.weight, v => item.weight = Math.Max(0, v)).Into(row);
            Ui.FloatField("Cost (gp)", item.costGp, v => item.costGp = Math.Max(0, v)).Into(body);

            if (GearTab.CanEquip(item)) Ui.Toggle("Equipped (worn or wielded)", item.equipped, v => item.equipped = v).Into(body);
            Ui.Toggle("Carried (counts toward load)", item.carried, v => item.carried = v).Into(body);

            if (item.kind == ItemKind.Weapon) WeaponFields(body, item);
            if (item.kind == ItemKind.Armor || item.kind == ItemKind.Shield) ArmorFields(body, item);

            Ui.Text("Bonuses while equipped", "explain-heading").Into(body);
            var effects = Ui.Div().Into(body);
            void FillEffects()
            {
                effects.Clear();
                if (item.modifiers.Count == 0)
                    Ui.Text("For magic items: e.g. Ring of protection gives +2 deflection to AC, Cloak of resistance +1 resistance to saves.", "hint").Into(effects);
                foreach (var m in item.modifiers)
                {
                    var mod = m;
                    Ui.Btn(mod.ToString(), () => ModifierEditor.Show(mod, false, FillEffects, () =>
                    {
                        item.modifiers.Remove(mod);
                        FillEffects();
                    }), "btn-flat", "menu-item").Into(effects);
                }
            }
            FillEffects();
            Ui.Btn("+ Add bonus", () =>
            {
                var m = new Modifier(Targets.AC, BonusType.Deflection, 1, item.name);
                ModifierEditor.Show(m, true, () => { item.modifiers.Add(m); FillEffects(); }, null);
            }, "btn-flat", "chip").Into(body);

            Ui.Field("Notes", item.notes, v => item.notes = v, multiline: true).Into(body);
        }

        static void WeaponFields(VisualElement body, InventoryItem item)
        {
            Ui.Text("Weapon", "explain-heading").Into(body);
            var row = Ui.Row("field-row").Into(body);
            Ui.Field("Damage", item.damage, v => item.damage = v).Into(row);
            Ui.Field("Critical", item.critical, v => item.critical = v).Into(row);
            row = Ui.Row("field-row").Into(body);
            Ui.IntField("Range (ft)", item.rangeFt, v => item.rangeFt = Math.Max(0, v)).Into(row);
            Ui.IntField("Enhancement", item.enhancement, v => item.enhancement = Mathf.Clamp(v, 0, 10)).Into(row);
            Ui.Dropdown("Wielded", UseNames, (int)item.weaponUse, i => item.weaponUse = (WeaponUse)i).Into(body);
            Ui.Field("Damage type", item.damageType, v => item.damageType = v).Into(body);
            Ui.Field("Base weapon (for Weapon Focus)", item.baseWeapon, v => item.baseWeapon = v).Into(body);
            Ui.Toggle("Masterwork (+1 attack)", item.masterwork, v => item.masterwork = v).Into(body);
            Ui.Toggle("Works with Weapon Finesse", item.finesse, v => item.finesse = v).Into(body);
        }

        static void ArmorFields(VisualElement body, InventoryItem item)
        {
            Ui.Text(item.kind == ItemKind.Shield ? "Shield" : "Armor", "explain-heading").Into(body);
            if (item.kind == ItemKind.Armor)
            {
                var categories = ArmorNames.GetRange(1, 3);
                Ui.Dropdown("Category", categories, Math.Max(0, (int)item.armorCategory - 1), i => item.armorCategory = (ArmorCategory)(i + 1)).Into(body);
            }
            var row = Ui.Row("field-row").Into(body);
            Ui.IntField("AC bonus", item.armorBonus, v => item.armorBonus = Math.Max(0, v)).Into(row);
            Ui.IntField("Enhancement", item.enhancement, v => item.enhancement = Mathf.Clamp(v, 0, 10)).Into(row);
            row = Ui.Row("field-row").Into(body);
            Ui.IntField("Max Dex (99 = none)", item.maxDex, v => item.maxDex = Mathf.Clamp(v, 0, 99)).Into(row);
            Ui.IntField("Check penalty", item.armorCheckPenalty, v => item.armorCheckPenalty = Math.Min(0, v)).Into(row);
            Ui.IntField("Spell failure %", item.spellFailure, v => item.spellFailure = Mathf.Clamp(v, 0, 100)).Into(body);
            Ui.Toggle("Masterwork (penalty 1 lower)", item.masterwork, v => item.masterwork = v).Into(body);
        }
    }
}

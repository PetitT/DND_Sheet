using System;
using System.Collections.Generic;
using DnD.Core;
using UnityEngine.UIElements;

namespace DnD.App
{
    /// <summary>Money, encumbrance and inventory.</summary>
    public static class GearTab
    {
        public static void Build(SheetScreen s, VisualElement root)
        {
            var c = s.C;
            var sheet = s.S;

            var money = Ui.Section(root, "Money", $"{c.money.TotalGp:0.##} gp total");
            var coins = Ui.Row("coin-row").Into(money);
            Coin(coins, "PP", c.money.pp, v => { c.money.pp = v; s.Changed(); });
            Coin(coins, "GP", c.money.gp, v => { c.money.gp = v; s.Changed(); });
            Coin(coins, "SP", c.money.sp, v => { c.money.sp = v; s.Changed(); });
            Coin(coins, "CP", c.money.cp, v => { c.money.cp = v; s.Changed(); });

            var load = Ui.Section(root, "Load", LoadName(sheet.load));
            var bar = Ui.Div("load-track").Into(load);
            float pct = sheet.heavyLoad <= 0 ? 1 : Math.Min(1, sheet.carriedWeight / sheet.heavyLoad);
            var fill = Ui.Div("load-fill").Into(bar);
            fill.style.width = Length.Percent(pct * 100f);
            fill.EnableInClassList("load-medium", sheet.load == LoadCategory.Medium);
            fill.EnableInClassList("load-heavy", sheet.load >= LoadCategory.Heavy);
            Ui.Text($"{Ui.Weight(sheet.carriedWeight)} carried  ·  light {sheet.lightLoad:0}  ·  medium {sheet.mediumLoad:0}  ·  heavy {sheet.heavyLoad:0}", "hint").Into(load);
            var row = Ui.Row("stat-row").Into(load);
            row.Add(Ui.StatBox("Armor penalty", sheet.armorCheckPenalty.ToString(), null));
            row.Add(Ui.StatBox("Max Dex", sheet.maxDexBonus >= 99 ? "-" : Ui.Signed(sheet.maxDexBonus), null));
            row.Add(Ui.StatBox("Spell failure", $"{sheet.arcaneSpellFailure}%", null));

            var add = Ui.Btn("Add", () => AddItem(s));
            var equipped = new List<InventoryItem>();
            var carried = new List<InventoryItem>();
            var stored = new List<InventoryItem>();
            foreach (var item in c.inventory)
            {
                if (item.equipped) equipped.Add(item);
                else if (item.carried) carried.Add(item);
                else stored.Add(item);
            }
            var list = Ui.Section(root, "Equipped", null, add);
            if (equipped.Count == 0) Ui.Text("Nothing equipped. Tap the circle next to an item to wear or wield it.", "hint").Into(list);
            foreach (var item in equipped) list.Add(ItemRow(s, item));

            if (carried.Count > 0)
            {
                var bag = Ui.Section(root, "Carried");
                foreach (var item in carried) bag.Add(ItemRow(s, item));
            }
            if (stored.Count > 0)
            {
                var home = Ui.Section(root, "Not carried", "doesn't count toward load");
                foreach (var item in stored) home.Add(ItemRow(s, item));
            }
        }

        static void Coin(VisualElement parent, string label, int value, Action<int> set)
        {
            var f = Ui.IntField(label, value, v => set(Math.Max(0, v))).Into(parent);
            f.AddToClassList("coin-field");
        }

        static string LoadName(LoadCategory l) => l switch
        {
            LoadCategory.Light => "Light load",
            LoadCategory.Medium => "Medium load: speed reduced, max Dex +3, -3 armor check",
            LoadCategory.Heavy => "Heavy load: speed reduced, max Dex +1, -6 armor check",
            _ => "Overloaded!",
        };

        public static bool CanEquip(InventoryItem item) =>
            item.kind == ItemKind.Weapon || item.kind == ItemKind.Armor || item.kind == ItemKind.Shield || item.kind == ItemKind.Magic;

        /// <summary>Equips an item; wearing new armor or a shield takes off the previous one.</summary>
        public static void SetEquipped(Character c, InventoryItem item, bool equipped)
        {
            item.equipped = equipped;
            if (!equipped) return;
            item.carried = true;
            if (item.kind != ItemKind.Armor && item.kind != ItemKind.Shield) return;
            foreach (var other in c.inventory)
                if (other != item && other.kind == item.kind) other.equipped = false;
        }

        static VisualElement ItemRow(SheetScreen s, InventoryItem item)
        {
            var row = Ui.Row("item-row");
            if (CanEquip(item))
            {
                var t = Ui.Toggle("", item.equipped, v => { SetEquipped(s.C, item, v); s.Changed(); }).Into(row);
                t.AddToClassList("equip-toggle");
            }
            else
            {
                Ui.Div("equip-spacer").Into(row);
            }
            var info = Ui.Div("item-info", "tappable").Into(row);
            string name = item.quantity > 1 ? $"{item.name}  x{item.quantity}" : item.name;
            Ui.Text(name, "item-name").Into(info);
            string detail = Detail(item);
            if (!string.IsNullOrEmpty(detail)) Ui.Text(detail, "item-detail").Into(info);
            Ui.Text(Ui.Weight(item.TotalWeight), "item-weight").Into(row);
            info.RegisterCallback<ClickEvent>(_ => ItemEditor.Show(s, item));
            return row;
        }

        static string Detail(InventoryItem item)
        {
            var parts = new List<string>();
            switch (item.kind)
            {
                case ItemKind.Weapon:
                    if (!string.IsNullOrEmpty(item.damage)) parts.Add(item.damage);
                    if (!string.IsNullOrEmpty(item.critical)) parts.Add(item.critical);
                    if (item.rangeFt > 0) parts.Add($"{item.rangeFt} ft");
                    break;
                case ItemKind.Armor:
                case ItemKind.Shield:
                    parts.Add($"AC +{item.armorBonus + item.enhancement}");
                    if (item.maxDex < 99) parts.Add($"max Dex +{item.maxDex}");
                    if (item.armorCheckPenalty != 0) parts.Add($"penalty {item.armorCheckPenalty}");
                    break;
            }
            if (item.enhancement > 0 && item.kind != ItemKind.Armor && item.kind != ItemKind.Shield) parts.Insert(0, $"+{item.enhancement}");
            else if (item.masterwork && item.enhancement == 0) parts.Insert(0, "masterwork");
            foreach (var m in item.modifiers) parts.Add(m.ToString());
            if (!string.IsNullOrEmpty(item.notes)) parts.Add(item.notes);
            return string.Join("  ·  ", parts);
        }

        static void AddItem(SheetScreen s)
        {
            var size = s.S.size;
            Dialogs.Show("Add item", (body, handle) =>
            {
                void Option(string text, Action pick) =>
                    Ui.Btn(text, () => { handle.Close(); pick(); }, "btn-flat", "menu-item").Into(body);

                Option("Weapon", () => Dialogs.Pick("Weapons", Srd.Weapons, w => w.name,
                    w => $"{w.category} · {(size <= Size.Small ? w.damageSmall : w.damageMedium)} · {w.critical} · {Ui.Gp(w.cost)}",
                    w => Added(s, ItemFactory.FromWeapon(w, size))));
                Option("Armor or shield", () => Dialogs.Pick("Armor & shields", Srd.Armors, a => a.name,
                    a => $"{a.category} · AC +{a.bonus} · {Ui.Gp(a.cost)}",
                    a => Added(s, ItemFactory.FromArmor(a, size))));
                Option("Adventuring gear", () => Dialogs.Pick("Gear", Srd.Gear, g => g.name,
                    g => $"{Ui.Gp(g.cost)} · {Ui.Weight(g.weight)}",
                    g => Added(s, ItemFactory.FromGear(g))));
                Option("Custom or magic item", () =>
                {
                    var item = new InventoryItem { name = "New item", kind = ItemKind.Magic };
                    ItemEditor.Show(s, item, isNew: true);
                });
            }, new Dialogs.DialogButton("Cancel"));
        }

        static void Added(SheetScreen s, InventoryItem item)
        {
            s.C.inventory.Add(item);
            s.Changed();
            Dialogs.Toast($"{item.name} added");
        }
    }
}

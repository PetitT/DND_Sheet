using System.Collections.Generic;

namespace DnD.Core
{
    public static partial class Srd
    {
        static WeaponDef W(string name, WeaponCategory cat, WeaponUse use, float cost, string dmgS, string dmgM,
            string crit, int range, float weight, string type) =>
            new WeaponDef
            {
                name = name, category = cat, use = use, cost = cost, damageSmall = dmgS, damageMedium = dmgM,
                critical = crit, range = range, weight = weight, damageType = type,
            };

        const WeaponCategory Sim = WeaponCategory.Simple;
        const WeaponCategory Mar = WeaponCategory.Martial;
        const WeaponCategory Exo = WeaponCategory.Exotic;
        const WeaponUse Lt = WeaponUse.Light;
        const WeaponUse One = WeaponUse.OneHanded;
        const WeaponUse Two = WeaponUse.TwoHanded;
        const WeaponUse Rng = WeaponUse.Ranged;

        public static readonly IReadOnlyList<WeaponDef> Weapons = new List<WeaponDef>
        {
            // Simple
            W("Unarmed strike", Sim, WeaponUse.Unarmed, 0, "1d2", "1d3", "x2", 0, 0, "Bludgeoning (nonlethal)"),
            W("Gauntlet", Sim, Lt, 2, "1d2", "1d3", "x2", 0, 1, "Bludgeoning"),
            W("Dagger", Sim, Lt, 2, "1d3", "1d4", "19-20/x2", 10, 1, "Piercing or slashing"),
            W("Dagger, punching", Sim, Lt, 2, "1d3", "1d4", "x3", 0, 1, "Piercing"),
            W("Gauntlet, spiked", Sim, Lt, 5, "1d3", "1d4", "x2", 0, 1, "Piercing"),
            W("Mace, light", Sim, Lt, 5, "1d4", "1d6", "x2", 0, 4, "Bludgeoning"),
            W("Sickle", Sim, Lt, 6, "1d4", "1d6", "x2", 0, 2, "Slashing"),
            W("Club", Sim, One, 0, "1d4", "1d6", "x2", 10, 3, "Bludgeoning"),
            W("Mace, heavy", Sim, One, 12, "1d6", "1d8", "x2", 0, 8, "Bludgeoning"),
            W("Morningstar", Sim, One, 8, "1d6", "1d8", "x2", 0, 6, "Bludgeoning and piercing"),
            W("Shortspear", Sim, One, 1, "1d4", "1d6", "x2", 20, 3, "Piercing"),
            W("Longspear", Sim, Two, 5, "1d6", "1d8", "x3", 0, 9, "Piercing (reach)"),
            W("Quarterstaff", Sim, Two, 0, "1d4/1d4", "1d6/1d6", "x2", 0, 4, "Bludgeoning (double)"),
            W("Spear", Sim, Two, 2, "1d6", "1d8", "x3", 20, 6, "Piercing"),
            W("Crossbow, heavy", Sim, Rng, 50, "1d8", "1d10", "19-20/x2", 120, 8, "Piercing"),
            W("Crossbow, light", Sim, Rng, 35, "1d6", "1d8", "19-20/x2", 80, 4, "Piercing"),
            W("Dart", Sim, Rng, 0.5f, "1d3", "1d4", "x2", 20, 0.5f, "Piercing (thrown)"),
            W("Javelin", Sim, Rng, 1, "1d4", "1d6", "x2", 30, 2, "Piercing (thrown)"),
            W("Sling", Sim, Rng, 0, "1d3", "1d4", "x2", 50, 0, "Bludgeoning"),
            // Martial
            W("Axe, throwing", Mar, Lt, 8, "1d4", "1d6", "x2", 10, 2, "Slashing"),
            W("Hammer, light", Mar, Lt, 1, "1d3", "1d4", "x2", 20, 2, "Bludgeoning"),
            W("Handaxe", Mar, Lt, 6, "1d4", "1d6", "x3", 0, 3, "Slashing"),
            W("Kukri", Mar, Lt, 8, "1d3", "1d4", "18-20/x2", 0, 2, "Slashing"),
            W("Pick, light", Mar, Lt, 4, "1d3", "1d4", "x4", 0, 3, "Piercing"),
            W("Sap", Mar, Lt, 1, "1d4", "1d6", "x2", 0, 2, "Bludgeoning (nonlethal)"),
            W("Sword, short", Mar, Lt, 10, "1d4", "1d6", "19-20/x2", 0, 2, "Piercing"),
            W("Battleaxe", Mar, One, 10, "1d6", "1d8", "x3", 0, 6, "Slashing"),
            W("Flail", Mar, One, 8, "1d6", "1d8", "x2", 0, 5, "Bludgeoning"),
            W("Longsword", Mar, One, 15, "1d6", "1d8", "19-20/x2", 0, 4, "Slashing"),
            W("Pick, heavy", Mar, One, 8, "1d4", "1d6", "x4", 0, 6, "Piercing"),
            W("Rapier", Mar, One, 20, "1d4", "1d6", "18-20/x2", 0, 2, "Piercing"),
            W("Scimitar", Mar, One, 15, "1d4", "1d6", "18-20/x2", 0, 4, "Slashing"),
            W("Trident", Mar, One, 15, "1d6", "1d8", "x2", 10, 4, "Piercing"),
            W("Warhammer", Mar, One, 12, "1d6", "1d8", "x3", 0, 5, "Bludgeoning"),
            W("Falchion", Mar, Two, 75, "1d6", "2d4", "18-20/x2", 0, 8, "Slashing"),
            W("Glaive", Mar, Two, 8, "1d8", "1d10", "x3", 0, 10, "Slashing (reach)"),
            W("Greataxe", Mar, Two, 20, "1d10", "1d12", "x3", 0, 12, "Slashing"),
            W("Greatclub", Mar, Two, 5, "1d8", "1d10", "x2", 0, 8, "Bludgeoning"),
            W("Flail, heavy", Mar, Two, 15, "1d8", "1d10", "19-20/x2", 0, 10, "Bludgeoning"),
            W("Greatsword", Mar, Two, 50, "1d10", "2d6", "19-20/x2", 0, 8, "Slashing"),
            W("Guisarme", Mar, Two, 9, "1d6", "2d4", "x3", 0, 12, "Slashing (reach)"),
            W("Halberd", Mar, Two, 10, "1d8", "1d10", "x3", 0, 12, "Piercing or slashing"),
            W("Lance", Mar, Two, 10, "1d6", "1d8", "x3", 0, 10, "Piercing (reach)"),
            W("Ranseur", Mar, Two, 10, "1d6", "2d4", "x3", 0, 12, "Piercing (reach)"),
            W("Scythe", Mar, Two, 18, "1d6", "2d4", "x4", 0, 10, "Piercing or slashing"),
            W("Longbow", Mar, Rng, 75, "1d6", "1d8", "x3", 100, 3, "Piercing"),
            W("Longbow, composite", Mar, Rng, 100, "1d6", "1d8", "x3", 110, 3, "Piercing"),
            W("Shortbow", Mar, Rng, 30, "1d4", "1d6", "x3", 60, 2, "Piercing"),
            W("Shortbow, composite", Mar, Rng, 75, "1d4", "1d6", "x3", 70, 2, "Piercing"),
            // Exotic
            W("Kama", Exo, Lt, 2, "1d4", "1d6", "x2", 0, 2, "Slashing"),
            W("Nunchaku", Exo, Lt, 2, "1d4", "1d6", "x2", 0, 2, "Bludgeoning"),
            W("Sai", Exo, Lt, 1, "1d3", "1d4", "x2", 10, 1, "Bludgeoning"),
            W("Siangham", Exo, Lt, 3, "1d4", "1d6", "x2", 0, 1, "Piercing"),
            W("Sword, bastard", Exo, One, 35, "1d8", "1d10", "19-20/x2", 0, 6, "Slashing"),
            W("Waraxe, dwarven", Exo, One, 30, "1d8", "1d10", "x3", 0, 8, "Slashing"),
            W("Whip", Exo, One, 1, "1d2", "1d3", "x2", 0, 2, "Slashing (nonlethal, reach 15 ft)"),
            W("Axe, orc double", Exo, Two, 60, "1d6/1d6", "1d8/1d8", "x3", 0, 15, "Slashing (double)"),
            W("Chain, spiked", Exo, Two, 25, "1d6", "2d4", "x2", 0, 10, "Piercing (reach)"),
            W("Flail, dire", Exo, Two, 90, "1d6/1d6", "1d8/1d8", "x2", 0, 10, "Bludgeoning (double)"),
            W("Hammer, gnome hooked", Exo, Two, 20, "1d6/1d4", "1d8/1d6", "x3/x4", 0, 6, "Bludgeoning and piercing (double)"),
            W("Sword, two-bladed", Exo, Two, 100, "1d6/1d6", "1d8/1d8", "19-20/x2", 0, 10, "Slashing (double)"),
            W("Urgrosh, dwarven", Exo, Two, 50, "1d6/1d4", "1d8/1d6", "x3", 0, 12, "Slashing or piercing (double)"),
            W("Bolas", Exo, Rng, 5, "1d3", "1d4", "x2", 10, 2, "Bludgeoning (nonlethal, thrown)"),
            W("Crossbow, hand", Exo, Rng, 100, "1d3", "1d4", "19-20/x2", 30, 2, "Piercing"),
            W("Crossbow, repeating heavy", Exo, Rng, 400, "1d8", "1d10", "19-20/x2", 120, 12, "Piercing"),
            W("Crossbow, repeating light", Exo, Rng, 250, "1d6", "1d8", "19-20/x2", 80, 6, "Piercing"),
            W("Net", Exo, Rng, 20, "-", "-", "-", 10, 6, "Entangles (thrown)"),
            W("Shuriken (5)", Exo, Rng, 1, "1", "1d2", "x2", 10, 0.5f, "Piercing (thrown)"),
        };

        static ArmorDef A(string name, ArmorCategory cat, float cost, int bonus, int maxDex, int acp, int asf, float weight) =>
            new ArmorDef { name = name, category = cat, cost = cost, bonus = bonus, maxDex = maxDex, checkPenalty = acp, spellFailure = asf, weight = weight };

        const int NoMax = 99;

        public static readonly IReadOnlyList<ArmorDef> Armors = new List<ArmorDef>
        {
            A("Padded", ArmorCategory.Light, 5, 1, 8, 0, 5, 10),
            A("Leather", ArmorCategory.Light, 10, 2, 6, 0, 10, 15),
            A("Studded leather", ArmorCategory.Light, 25, 3, 5, -1, 15, 20),
            A("Chain shirt", ArmorCategory.Light, 100, 4, 4, -2, 20, 25),
            A("Hide", ArmorCategory.Medium, 15, 3, 4, -3, 20, 25),
            A("Scale mail", ArmorCategory.Medium, 50, 4, 3, -4, 25, 30),
            A("Chainmail", ArmorCategory.Medium, 150, 5, 2, -5, 30, 40),
            A("Breastplate", ArmorCategory.Medium, 200, 5, 3, -4, 25, 30),
            A("Splint mail", ArmorCategory.Heavy, 200, 6, 0, -7, 40, 45),
            A("Banded mail", ArmorCategory.Heavy, 250, 6, 1, -6, 35, 35),
            A("Half-plate", ArmorCategory.Heavy, 600, 7, 0, -7, 40, 50),
            A("Full plate", ArmorCategory.Heavy, 1500, 8, 1, -6, 35, 50),
            A("Buckler", ArmorCategory.Shield, 15, 1, NoMax, -1, 5, 5),
            A("Shield, light wooden", ArmorCategory.Shield, 3, 1, NoMax, -1, 5, 5),
            A("Shield, light steel", ArmorCategory.Shield, 9, 1, NoMax, -1, 5, 6),
            A("Shield, heavy wooden", ArmorCategory.Shield, 7, 2, NoMax, -2, 15, 10),
            A("Shield, heavy steel", ArmorCategory.Shield, 20, 2, NoMax, -2, 15, 15),
            A("Shield, tower", ArmorCategory.Shield, 30, 4, 2, -10, 50, 45),
        };

        public static readonly IReadOnlyList<GearDef> Gear = new List<GearDef>
        {
            new GearDef("Arrows (20)", 1, 3),
            new GearDef("Bolts, crossbow (10)", 1, 1),
            new GearDef("Bullets, sling (10)", 0.1f, 5),
            new GearDef("Backpack (empty)", 2, 2),
            new GearDef("Bedroll", 0.1f, 5),
            new GearDef("Belt pouch (empty)", 1, 0.5f),
            new GearDef("Blanket, winter", 0.5f, 3),
            new GearDef("Candle", 0.01f, 0),
            new GearDef("Caltrops", 1, 2),
            new GearDef("Chalk, 1 piece", 0.01f, 0),
            new GearDef("Crowbar", 2, 5),
            new GearDef("Flint and steel", 1, 0),
            new GearDef("Grappling hook", 1, 4),
            new GearDef("Hammer", 0.5f, 2),
            new GearDef("Ink (1 oz. vial)", 8, 0),
            new GearDef("Inkpen", 0.1f, 0),
            new GearDef("Lantern, hooded", 7, 2),
            new GearDef("Manacles", 15, 2),
            new GearDef("Mirror, small steel", 10, 0.5f),
            new GearDef("Oil (1-pint flask)", 0.1f, 1),
            new GearDef("Paper (sheet)", 0.4f, 0),
            new GearDef("Parchment (sheet)", 0.2f, 0),
            new GearDef("Piton", 0.1f, 0.5f),
            new GearDef("Pole, 10-foot", 0.2f, 8),
            new GearDef("Rations, trail (per day)", 0.5f, 1),
            new GearDef("Rope, hempen (50 ft.)", 1, 10),
            new GearDef("Rope, silk (50 ft.)", 10, 5),
            new GearDef("Sack (empty)", 0.1f, 0.5f),
            new GearDef("Spell component pouch", 5, 2),
            new GearDef("Spellbook, wizard's (blank)", 15, 3),
            new GearDef("Holy symbol, wooden", 1, 0),
            new GearDef("Holy symbol, silver", 25, 1),
            new GearDef("Tent", 10, 20),
            new GearDef("Torch", 0.01f, 1),
            new GearDef("Waterskin", 1, 4),
            new GearDef("Whetstone", 0.02f, 1),
            new GearDef("Artisan's tools", 5, 5),
            new GearDef("Climber's kit", 80, 5),
            new GearDef("Disguise kit", 50, 8),
            new GearDef("Healer's kit", 50, 1),
            new GearDef("Magnifying glass", 100, 0),
            new GearDef("Thieves' tools", 30, 1),
            new GearDef("Thieves' tools, masterwork", 100, 2),
            new GearDef("Explorer's outfit", 10, 8),
            new GearDef("Traveler's outfit", 1, 5),
            new GearDef("Acid (flask)", 10, 1, ItemKind.Consumable),
            new GearDef("Alchemist's fire (flask)", 20, 1, ItemKind.Consumable),
            new GearDef("Antitoxin (vial)", 50, 0, ItemKind.Consumable),
            new GearDef("Holy water (flask)", 25, 1, ItemKind.Consumable),
            new GearDef("Smokestick", 20, 0.5f, ItemKind.Consumable),
            new GearDef("Sunrod", 2, 1, ItemKind.Consumable),
            new GearDef("Tanglefoot bag", 50, 4, ItemKind.Consumable),
            new GearDef("Thunderstone", 30, 1, ItemKind.Consumable),
            new GearDef("Tindertwig", 1, 0, ItemKind.Consumable),
            new GearDef("Potion of cure light wounds", 50, 0, ItemKind.Consumable),
            new GearDef("Potion of cure moderate wounds", 300, 0, ItemKind.Consumable),
            new GearDef("Everburning torch", 110, 1, ItemKind.Magic),
        };

        /// <summary>Weapons usable with Weapon Finesse besides light weapons.</summary>
        public static bool IsFinesseWeapon(WeaponDef w) =>
            w.use == WeaponUse.Light || w.use == WeaponUse.Unarmed ||
            w.name == "Rapier" || w.name == "Whip" || w.name == "Chain, spiked";
    }
}

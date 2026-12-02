using System;
using System.Collections.Generic;

namespace DnD.Core
{
    /// <summary>Lookups and tables from the D&amp;D 3.5 SRD.</summary>
    public static partial class Srd
    {
        public static readonly string[] Alignments =
        {
            "Lawful Good", "Neutral Good", "Chaotic Good",
            "Lawful Neutral", "True Neutral", "Chaotic Neutral",
            "Lawful Evil", "Neutral Evil", "Chaotic Evil",
        };

        public static readonly string[] SpellSchools =
        {
            "Abjuration", "Conjuration", "Divination", "Enchantment",
            "Evocation", "Illusion", "Necromancy", "Transmutation",
        };

        static Dictionary<string, RaceDef> raceById;
        static Dictionary<string, ClassDef> classById;
        static Dictionary<string, SkillDef> skillById;
        static Dictionary<string, FeatDef> featById;

        public static RaceDef FindRace(string id) => Find(ref raceById, Races, r => r.id, id);
        public static ClassDef FindClass(string id) => Find(ref classById, Classes, c => c.id, id);
        public static SkillDef FindSkill(string id) => Find(ref skillById, Skills, s => s.id, id);
        public static FeatDef FindFeat(string id) => Find(ref featById, Feats, f => f.id, id);

        public static RaceDef RaceOrDefault(string id) => FindRace(id) ?? Races[0];

        public static WeaponDef FindWeapon(string name)
        {
            foreach (var w in Weapons) if (string.Equals(w.name, name, StringComparison.OrdinalIgnoreCase)) return w;
            return null;
        }

        public static GearDef FindGear(string name)
        {
            foreach (var g in Gear) if (string.Equals(g.name, name, StringComparison.OrdinalIgnoreCase)) return g;
            return null;
        }

        public static ArmorDef FindArmor(string name)
        {
            foreach (var a in Armors) if (string.Equals(a.name, name, StringComparison.OrdinalIgnoreCase)) return a;
            return null;
        }

        static T Find<T>(ref Dictionary<string, T> cache, IReadOnlyList<T> list, Func<T, string> key, string id) where T : class
        {
            if (id == null) return null;
            if (cache == null)
            {
                cache = new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase);
                foreach (var item in list) cache[key(item)] = item;
            }
            return cache.TryGetValue(id, out var found) ? found : null;
        }

        public static int AbilityModifier(int score) => (int)Math.Floor((score - 10) / 2.0);

        public static int ExperienceForLevel(int level) => level <= 1 ? 0 : 1000 * level * (level - 1) / 2;

        public static int SizeModifier(Size size)
        {
            switch (size)
            {
                case Size.Fine: return 8;
                case Size.Diminutive: return 4;
                case Size.Tiny: return 2;
                case Size.Small: return 1;
                case Size.Large: return -1;
                case Size.Huge: return -2;
                case Size.Gargantuan: return -4;
                case Size.Colossal: return -8;
                default: return 0;
            }
        }

        public static int GrappleSizeModifier(Size size) => size switch
        {
            Size.Fine => -16, Size.Diminutive => -12, Size.Tiny => -8, Size.Small => -4,
            Size.Large => 4, Size.Huge => 8, Size.Gargantuan => 12, Size.Colossal => 16,
            _ => 0,
        };

        public static int HideSizeModifier(Size size) => -GrappleSizeModifier(size);

        static readonly int[] HeavyLoadByStrength =
        {
            0, 10, 20, 30, 40, 50, 60, 70, 80, 90, 100, 115, 130, 150, 175, 200, 230, 260, 300, 350,
            400, 460, 520, 600, 700, 800, 920, 1040, 1200, 1400,
        };

        static readonly int[] LightLoadByStrength =
        {
            0, 3, 6, 10, 13, 16, 20, 23, 26, 30, 33, 38, 43, 50, 58, 66, 76, 86, 100, 116,
            133, 153, 173, 200, 233, 266, 306, 346, 400, 466,
        };

        static readonly int[] MediumLoadByStrength =
        {
            0, 6, 13, 20, 26, 33, 40, 46, 53, 60, 66, 76, 86, 100, 116, 133, 153, 173, 200, 233,
            266, 306, 346, 400, 466, 533, 613, 693, 800, 933,
        };

        /// <summary>Maximum light, medium and heavy loads in pounds, for a biped of the given size.</summary>
        public static (float light, float medium, float heavy) CarryingCapacity(int strength, Size size)
        {
            if (strength <= 0) return (0, 0, 0);
            int multiplier = 1;
            int str = strength;
            while (str > 29)
            {
                str -= 10;
                multiplier *= 4;
            }
            float sizeFactor = size switch
            {
                Size.Fine => 0.125f, Size.Diminutive => 0.25f, Size.Tiny => 0.5f, Size.Small => 0.75f,
                Size.Large => 2f, Size.Huge => 4f, Size.Gargantuan => 8f, Size.Colossal => 16f,
                _ => 1f,
            };
            float f = multiplier * sizeFactor;
            return (LightLoadByStrength[str] * f, MediumLoadByStrength[str] * f, HeavyLoadByStrength[str] * f);
        }

        /// <summary>Speed in medium/heavy armor or load: 30 → 20, 20 → 15, 40 → 30.</summary>
        public static int ReducedSpeed(int speed)
        {
            if (speed <= 5) return speed;
            return (int)Math.Ceiling(speed * 2 / 3.0 / 5.0) * 5;
        }

        public static string FormatBonus(int value) => value >= 0 ? "+" + value : value.ToString();
    }
}

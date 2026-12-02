using System;
using System.Collections.Generic;

namespace DnD.Core
{
    /// <summary>A bonus or penalty applied to one character value.</summary>
    [Serializable]
    public class Modifier
    {
        /// <summary>One of <see cref="Targets"/>, or "Skill:&lt;skillId&gt;".</summary>
        public string target = Targets.AC;
        public BonusType type = BonusType.Untyped;
        public int value;
        public string source = "";
        public bool active = true;

        public Modifier() { }

        public Modifier(string target, BonusType type, int value, string source = "")
        {
            this.target = target;
            this.type = type;
            this.value = value;
            this.source = source ?? "";
        }

        public override string ToString()
        {
            string sign = value >= 0 ? "+" : "";
            string typeName = type == BonusType.Untyped ? "" : " " + type;
            return $"{sign}{value}{typeName} {Targets.DisplayName(target)}";
        }
    }

    /// <summary>Names of values a <see cref="Modifier"/> can change.</summary>
    public static class Targets
    {
        public const string Str = "Str";
        public const string Dex = "Dex";
        public const string Con = "Con";
        public const string Int = "Int";
        public const string Wis = "Wis";
        public const string Cha = "Cha";
        public const string AC = "AC";
        public const string Initiative = "Init";
        public const string Fort = "Fort";
        public const string Ref = "Ref";
        public const string Will = "Will";
        public const string AllSaves = "Saves";
        public const string Attack = "Attack";
        public const string MeleeAttack = "MeleeAttack";
        public const string RangedAttack = "RangedAttack";
        public const string Damage = "Damage";
        public const string Grapple = "Grapple";
        public const string HP = "HP";
        public const string Speed = "Speed";
        public const string AllSkills = "Skills";
        public const string SkillPrefix = "Skill:";

        public static string Skill(string skillId) => SkillPrefix + skillId;

        public static string Ability(Ability a) => a.ToString();

        /// <summary>Targets offered in the "add modifier" picker (skills are added separately).</summary>
        public static readonly string[] Common =
        {
            Str, Dex, Con, Int, Wis, Cha, AC, Initiative, Fort, Ref, Will, AllSaves,
            Attack, MeleeAttack, RangedAttack, Damage, Grapple, HP, Speed, AllSkills,
        };

        static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            { Str, "Strength" }, { Dex, "Dexterity" }, { Con, "Constitution" },
            { Int, "Intelligence" }, { Wis, "Wisdom" }, { Cha, "Charisma" },
            { AC, "Armor Class" }, { Initiative, "Initiative" },
            { Fort, "Fortitude" }, { Ref, "Reflex" }, { Will, "Will" }, { AllSaves, "all saves" },
            { Attack, "attack rolls" }, { MeleeAttack, "melee attacks" }, { RangedAttack, "ranged attacks" },
            { Damage, "damage" }, { Grapple, "grapple" }, { HP, "hit points" }, { Speed, "speed (ft)" },
            { AllSkills, "all skills" },
        };

        public static string DisplayName(string target)
        {
            if (string.IsNullOrEmpty(target)) return "";
            if (target.StartsWith(SkillPrefix, StringComparison.Ordinal))
            {
                var skill = Srd.FindSkill(target.Substring(SkillPrefix.Length));
                return skill != null ? skill.name : target.Substring(SkillPrefix.Length);
            }
            return Names.TryGetValue(target, out var n) ? n : target;
        }
    }
}

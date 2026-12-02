using System.Collections.Generic;

namespace DnD.Core
{
    /// <summary>Everything computed from a <see cref="Character"/>. Rebuild it after every change; it's cheap.</summary>
    public class CharacterSheet
    {
        public Character character;
        public RaceDef race;
        public Size size;
        public List<ClassInfo> classes = new List<ClassInfo>();
        public int level;
        public int nextLevelXp;

        public readonly Stat[] abilities = new Stat[6];
        public readonly int[] abilityMods = new int[6];

        public Stat maxHp;
        public int CurrentHp => maxHp.Total - character.damageTaken + character.temporaryHp;

        public Stat ac;
        public Stat touchAc;
        public Stat flatFootedAc;
        public Stat initiative;
        public Stat baseAttack;
        public int[] iterativeAttacks = { 0 };
        public Stat meleeAttack;
        public Stat rangedAttack;
        public Stat grapple;
        public Stat fortitude;
        public Stat reflex;
        public Stat will;
        public Stat speed;

        public List<SkillResult> skills = new List<SkillResult>();
        public int skillPointsTotal;
        public float skillPointsSpent;
        public int maxClassSkillRanks;
        public float maxCrossClassRanks;

        public int featsAvailable;
        public int featsTaken;
        public int abilityIncreasesAvailable;
        public int abilityIncreasesUsed;

        public float carriedWeight;
        public float lightLoad;
        public float mediumLoad;
        public float heavyLoad;
        public LoadCategory load;
        public int armorCheckPenalty;
        /// <summary>99 when nothing limits Dexterity.</summary>
        public int maxDexBonus = 99;
        public int arcaneSpellFailure;

        public List<AttackLine> attacks = new List<AttackLine>();
        public List<CasterInfo> casters = new List<CasterInfo>();
        public List<string> warnings = new List<string>();

        public int Mod(Ability a) => a == Ability.None ? 0 : abilityMods[(int)a];
        public int Score(Ability a) => a == Ability.None ? 0 : abilities[(int)a].Total;

        public string ClassSummary
        {
            get
            {
                if (classes.Count == 0) return "No class";
                var parts = new List<string>();
                foreach (var c in classes) parts.Add($"{c.name} {c.levels}");
                return string.Join(" / ", parts);
            }
        }

        public string IterativeText(int total)
        {
            var parts = new List<string>();
            int offset = total - baseAttack.Total;
            foreach (var b in iterativeAttacks) parts.Add(Srd.FormatBonus(b + offset));
            return string.Join("/", parts);
        }
    }

    public class SkillResult
    {
        public SkillDef def;
        public string subtype = "";
        public SkillRank entry;
        public float ranks;
        public bool classSkill;
        public bool usable;
        public float maxRanks;
        public Stat stat;

        public int Total => stat.Total;

        public string DisplayName =>
            def.hasSubtype && !string.IsNullOrEmpty(subtype) ? $"{def.name} ({subtype})" : def.name;
    }

    public class AttackLine
    {
        public InventoryItem item;
        public string name;
        public bool ranged;
        public Stat attack;
        public string attackText;
        public Stat damageBonus;
        public string damageText;
        public string critical;
        public int range;
        public string damageType;
    }

    public class CasterInfo
    {
        public string classId;
        public string className;
        public Ability ability;
        public int casterLevel;
        public bool spontaneous;
        public List<SpellLevelInfo> levels = new List<SpellLevelInfo>();
    }

    public class SpellLevelInfo
    {
        public int level;
        public int baseSlots;
        public int bonusSlots;
        public int domainSlots;
        public bool abilityTooLow;
        public int saveDc;
        public int used;

        public int Total => abilityTooLow ? 0 : baseSlots + bonusSlots + domainSlots;
    }
}

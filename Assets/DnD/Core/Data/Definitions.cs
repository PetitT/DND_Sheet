using System.Collections.Generic;

namespace DnD.Core
{
    // Read-only rules data. Built in code from the D&D 3.5 System Reference Document (Open Game License).

    public class RaceDef
    {
        public string id;
        public string name;
        public Size size = Size.Medium;
        public int speed = 30;
        /// <summary>Indexed by <see cref="Ability"/>.</summary>
        public int[] abilityAdjustments = new int[6];
        public string favoredClass = "any";
        public bool bonusFeat;
        /// <summary>Extra skill points: 4 at 1st level and 1 per level after (humans).</summary>
        public bool bonusSkillPoints;
        /// <summary>Medium/heavy armor and load don't reduce speed (dwarves).</summary>
        public bool ignoresEncumbranceSpeed;
        public List<Modifier> modifiers = new List<Modifier>();
        public string[] traits = new string[0];
    }

    public class ClassDef
    {
        public string id;
        public string name;
        public int hitDie;
        public Progression bab;
        public bool fortGood;
        public bool refGood;
        public bool willGood;
        public int skillPoints;
        /// <summary>Skill ids; "craft", "perform", "profession" cover every subtype, "knowledge" covers every Knowledge.</summary>
        public string[] classSkills = new string[0];
        public SpellcastingDef spellcasting;
        public string[] features = new string[0];
    }

    public class SpellcastingDef
    {
        public Ability ability;
        /// <summary>True for casters who don't prepare (sorcerer, bard).</summary>
        public bool spontaneous;
        /// <summary>Caster level = class level - this (paladin/ranger use half level, see <see cref="halfCasterLevel"/>).</summary>
        public bool halfCasterLevel;
        /// <summary>Cleric: one extra domain slot per spell level 1+.</summary>
        public bool domainSlot;
        /// <summary>[classLevel-1][spellLevel] = base spells per day. -1 = can't cast that level yet; 0 = only bonus spells.</summary>
        public int[][] perDay;
    }

    public class SkillDef
    {
        public string id;
        public string name;
        public Ability ability;
        public bool trainedOnly;
        /// <summary>Armor check penalty multiplier: 0 none, 1 normal, 2 for Swim.</summary>
        public int armorCheck;
        /// <summary>Craft / Perform / Profession: the player picks a subtype per entry.</summary>
        public bool hasSubtype;
        public bool isKnowledge;
    }

    public class SynergyDef
    {
        public string fromSkill;
        public string toSkill;
        public SynergyDef(string from, string to) { fromSkill = from; toSkill = to; }
    }

    public enum FeatParameter
    {
        None = 0,
        Skill = 1,
        Weapon = 2,
        SpellSchool = 3,
        Text = 4,
    }

    public class FeatDef
    {
        public string id;
        public string name;
        public string type = "General";
        public string prerequisites = "";
        public string benefit = "";
        public FeatParameter parameter;
        /// <summary>Fixed effects. For Skill Focus the target is filled from the chosen skill.</summary>
        public List<Modifier> modifiers = new List<Modifier>();
    }

    public class WeaponDef
    {
        public string name;
        public WeaponCategory category;
        public WeaponUse use;
        public float cost;
        public string damageSmall;
        public string damageMedium;
        public string critical;
        public int range;
        public float weight;
        public string damageType;
    }

    public class ArmorDef
    {
        public string name;
        public ArmorCategory category;
        public float cost;
        public int bonus;
        public int maxDex;
        public int checkPenalty;
        public int spellFailure;
        public float weight;
    }

    public class GearDef
    {
        public string name;
        public float cost;
        public float weight;
        public ItemKind kind;
        public GearDef(string name, float cost, float weight, ItemKind kind = ItemKind.Gear)
        {
            this.name = name;
            this.cost = cost;
            this.weight = weight;
            this.kind = kind;
        }
    }
}

using System;
using System.Collections.Generic;

namespace DnD.Core
{
    /// <summary>
    /// A player character as stored on disk. Holds only what the player chose or entered;
    /// every derived number (AC, saves, skill totals...) comes from <see cref="CharacterCalculator"/>.
    /// Public fields + [Serializable] so Unity's JsonUtility can save it.
    /// </summary>
    [Serializable]
    public class Character
    {
        /// <summary>2: ability scores and hit points are entered by the player instead of calculated.</summary>
        public const int CurrentSchemaVersion = 2;

        public int schemaVersion = CurrentSchemaVersion;
        public string id = Guid.NewGuid().ToString("N");
        public string name = "New Character";
        public string player = "";
        public string raceId = "human";
        public string alignment = "True Neutral";
        public string deity = "";
        public string gender = "";
        public int age;
        public string height = "";
        public string weight = "";
        public string languages = "Common";
        public string notes = "";
        public int experience;

        /// <summary>Ability scores as the player writes them (racial adjustments, level increases, items included), indexed by <see cref="Ability"/>.</summary>
        public int[] abilityScores = { 10, 10, 10, 10, 10, 10 };

        /// <summary>Temporary bonus or penalty the player writes per ability (spells, ability damage...).</summary>
        public int[] abilityTemp = new int[6];

        /// <summary>Class levels; the first entry is the class taken at 1st level.</summary>
        public List<ClassLevel> classes = new List<ClassLevel>();

        /// <summary>Hit points as the player writes them.</summary>
        public int maxHp;
        public int currentHp;
        public int nonlethalDamage;
        public int temporaryHp;

        // Schema 1 fields, read only to migrate older saves (see Migrations).
        public int[] abilityBase;
        public int[] abilityIncreases;
        public int hitDiceRolledTotal;
        public int damageTaken;

        public List<SkillRank> skills = new List<SkillRank>();
        public List<FeatEntry> feats = new List<FeatEntry>();
        public List<InventoryItem> inventory = new List<InventoryItem>();
        public Money money = new Money();

        /// <summary>Buffs, conditions, ability damage, anything else; each can be toggled on/off.</summary>
        public List<Modifier> customModifiers = new List<Modifier>();

        public List<SpellEntry> spells = new List<SpellEntry>();
        public List<SlotUsage> spellSlotsUsed = new List<SlotUsage>();

        public string createdUtc = DateTime.UtcNow.ToString("o");
        public string modifiedUtc = DateTime.UtcNow.ToString("o");

        public int TotalLevel
        {
            get
            {
                int total = 0;
                foreach (var c in classes) total += Math.Max(0, c.levels);
                return total;
            }
        }

        /// <summary>Fills in anything an older or hand-edited save file may be missing.</summary>
        public void EnsureValid()
        {
            if (string.IsNullOrEmpty(id)) id = Guid.NewGuid().ToString("N");
            classes ??= new List<ClassLevel>();
            if (schemaVersion < 2) Migrations.ToVersion2(this);
            if (abilityScores == null || abilityScores.Length != 6) abilityScores = Resize(abilityScores, 10);
            if (abilityTemp == null || abilityTemp.Length != 6) abilityTemp = Resize(abilityTemp, 0);
            abilityBase = null;
            abilityIncreases = null;
            foreach (var c in classes) c.customClassSkills ??= new List<string>();
            skills ??= new List<SkillRank>();
            feats ??= new List<FeatEntry>();
            inventory ??= new List<InventoryItem>();
            money ??= new Money();
            customModifiers ??= new List<Modifier>();
            spells ??= new List<SpellEntry>();
            spellSlotsUsed ??= new List<SlotUsage>();
            foreach (var f in feats) f.modifiers ??= new List<Modifier>();
            foreach (var i in inventory)
            {
                i.modifiers ??= new List<Modifier>();
                if (string.IsNullOrEmpty(i.id)) i.id = Guid.NewGuid().ToString("N");
            }
            schemaVersion = CurrentSchemaVersion;
        }

        static int[] Resize(int[] source, int fill)
        {
            var result = new int[6];
            for (int i = 0; i < 6; i++) result[i] = source != null && i < source.Length ? source[i] : fill;
            return result;
        }
    }

    [Serializable]
    public class ClassLevel
    {
        public string classId = "fighter";
        public int levels = 1;

        // Only used when classId == "custom" (prestige or NPC classes not in the SRD data).
        public string customName = "";
        public int customHitDie = 8;
        public Progression customBab = Progression.Average;
        public bool customFortGood;
        public bool customRefGood;
        public bool customWillGood;
        public int customSkillPoints = 2;
        public List<string> customClassSkills = new List<string>();

        public ClassLevel() { }

        public ClassLevel(string classId, int levels)
        {
            this.classId = classId;
            this.levels = levels;
        }
    }

    [Serializable]
    public class SkillRank
    {
        public string skillId;
        /// <summary>For Craft / Perform / Profession: e.g. "alchemy", "lute".</summary>
        public string subtype = "";
        /// <summary>Ranks; cross-class skills can have half ranks.</summary>
        public float ranks;

        public SkillRank() { }

        public SkillRank(string skillId, float ranks, string subtype = "")
        {
            this.skillId = skillId;
            this.ranks = ranks;
            this.subtype = subtype ?? "";
        }
    }

    [Serializable]
    public class FeatEntry
    {
        public string featId;
        /// <summary>Chosen option for feats like Skill Focus (a skill id) or Weapon Focus (a weapon name).</summary>
        public string parameter = "";
        /// <summary>Name when featId == "custom".</summary>
        public string customName = "";
        public string notes = "";
        /// <summary>Extra effects for custom feats.</summary>
        public List<Modifier> modifiers = new List<Modifier>();

        public FeatEntry() { }

        public FeatEntry(string featId, string parameter = "")
        {
            this.featId = featId;
            this.parameter = parameter ?? "";
        }
    }

    [Serializable]
    public class InventoryItem
    {
        public string id = Guid.NewGuid().ToString("N");
        public string name = "Item";
        public ItemKind kind = ItemKind.Gear;
        public int quantity = 1;
        public float costGp;
        /// <summary>Worn/wielded. Only equipped items give AC, bonuses and attack lines.</summary>
        public bool equipped;
        public string notes = "";

        /// <summary>Bonuses this item grants while equipped (e.g. Ring of Protection: Deflection +2 AC).</summary>
        public List<Modifier> modifiers = new List<Modifier>();

        public int enhancement;
        public bool masterwork;

        // Weapon
        /// <summary>SRD weapon this is based on, used to match Weapon Focus etc. (e.g. "Longsword").</summary>
        public string baseWeapon = "";
        public string damage = "";
        public string critical = "";
        public int rangeFt;
        public WeaponUse weaponUse = WeaponUse.OneHanded;
        public WeaponCategory weaponCategory = WeaponCategory.Simple;
        public string damageType = "";
        /// <summary>Can be used with Weapon Finesse.</summary>
        public bool finesse;

        // Armor & shields
        public ArmorCategory armorCategory = ArmorCategory.None;
        public int armorBonus;
        public int maxDex = 99;
        public int armorCheckPenalty;
        public int spellFailure;
    }

    [Serializable]
    public class Money
    {
        public int pp;
        public int gp;
        public int sp;
        public int cp;

        public int CoinCount => pp + gp + sp + cp;
        public double TotalGp => pp * 10 + gp + sp / 10.0 + cp / 100.0;
    }

    [Serializable]
    public class SpellEntry
    {
        public string name = "";
        public string classId = "";
        public int level;
        /// <summary>Times prepared today (prepared casters).</summary>
        public int prepared;
        public int cast;
        public string notes = "";
    }

    [Serializable]
    public class SlotUsage
    {
        public string classId;
        public int level;
        public int used;
    }
}

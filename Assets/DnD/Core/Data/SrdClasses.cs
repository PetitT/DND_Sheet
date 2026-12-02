using System.Collections.Generic;

namespace DnD.Core
{
    public static partial class Srd
    {
        public const string CustomClassId = "custom";

        // Spells per day tables (SRD). Row = class level 1..20, column = spell level 0..9.
        // -1 = no access yet, 0 = bonus spells only (from a high ability score).

        static readonly int[][] WizardPerDay =
        {
            new[] { 3, 1 }, new[] { 4, 2 }, new[] { 4, 2, 1 }, new[] { 4, 3, 2 }, new[] { 4, 3, 2, 1 },
            new[] { 4, 3, 3, 2 }, new[] { 4, 4, 3, 2, 1 }, new[] { 4, 4, 3, 3, 2 }, new[] { 4, 4, 4, 3, 2, 1 },
            new[] { 4, 4, 4, 3, 3, 2 }, new[] { 4, 4, 4, 4, 3, 2, 1 }, new[] { 4, 4, 4, 4, 3, 3, 2 },
            new[] { 4, 4, 4, 4, 4, 3, 2, 1 }, new[] { 4, 4, 4, 4, 4, 3, 3, 2 }, new[] { 4, 4, 4, 4, 4, 4, 3, 2, 1 },
            new[] { 4, 4, 4, 4, 4, 4, 3, 3, 2 }, new[] { 4, 4, 4, 4, 4, 4, 4, 3, 2, 1 },
            new[] { 4, 4, 4, 4, 4, 4, 4, 3, 3, 2 }, new[] { 4, 4, 4, 4, 4, 4, 4, 4, 3, 3 },
            new[] { 4, 4, 4, 4, 4, 4, 4, 4, 4, 4 },
        };

        // Cleric (without the domain slot) and druid share this table.
        static readonly int[][] DivinePerDay =
        {
            new[] { 3, 1 }, new[] { 4, 2 }, new[] { 4, 2, 1 }, new[] { 5, 3, 2 }, new[] { 5, 3, 2, 1 },
            new[] { 5, 3, 3, 2 }, new[] { 6, 4, 3, 2, 1 }, new[] { 6, 4, 3, 3, 2 }, new[] { 6, 4, 4, 3, 2, 1 },
            new[] { 6, 4, 4, 3, 3, 2 }, new[] { 6, 5, 4, 4, 3, 2, 1 }, new[] { 6, 5, 4, 4, 3, 3, 2 },
            new[] { 6, 5, 5, 4, 4, 3, 2, 1 }, new[] { 6, 5, 5, 4, 4, 3, 3, 2 }, new[] { 6, 5, 5, 5, 4, 4, 3, 2, 1 },
            new[] { 6, 5, 5, 5, 4, 4, 3, 3, 2 }, new[] { 6, 5, 5, 5, 5, 4, 4, 3, 2, 1 },
            new[] { 6, 5, 5, 5, 5, 4, 4, 3, 3, 2 }, new[] { 6, 5, 5, 5, 5, 5, 4, 4, 3, 3 },
            new[] { 6, 5, 5, 5, 5, 5, 4, 4, 4, 4 },
        };

        static readonly int[][] SorcererPerDay =
        {
            new[] { 5, 3 }, new[] { 6, 4 }, new[] { 6, 5 }, new[] { 6, 6, 3 }, new[] { 6, 6, 4 },
            new[] { 6, 6, 5, 3 }, new[] { 6, 6, 6, 4 }, new[] { 6, 6, 6, 5, 3 }, new[] { 6, 6, 6, 6, 4 },
            new[] { 6, 6, 6, 6, 5, 3 }, new[] { 6, 6, 6, 6, 6, 4 }, new[] { 6, 6, 6, 6, 6, 5, 3 },
            new[] { 6, 6, 6, 6, 6, 6, 4 }, new[] { 6, 6, 6, 6, 6, 6, 5, 3 }, new[] { 6, 6, 6, 6, 6, 6, 6, 4 },
            new[] { 6, 6, 6, 6, 6, 6, 6, 5, 3 }, new[] { 6, 6, 6, 6, 6, 6, 6, 6, 4 },
            new[] { 6, 6, 6, 6, 6, 6, 6, 6, 5, 3 }, new[] { 6, 6, 6, 6, 6, 6, 6, 6, 6, 4 },
            new[] { 6, 6, 6, 6, 6, 6, 6, 6, 6, 6 },
        };

        static readonly int[][] BardPerDay =
        {
            new[] { 2 }, new[] { 3, 0 }, new[] { 3, 1 }, new[] { 3, 2, 0 }, new[] { 3, 3, 1 },
            new[] { 3, 3, 2 }, new[] { 3, 3, 2, 0 }, new[] { 3, 3, 3, 1 }, new[] { 3, 3, 3, 2 },
            new[] { 3, 3, 3, 2, 0 }, new[] { 3, 3, 3, 3, 1 }, new[] { 3, 3, 3, 3, 2 },
            new[] { 3, 3, 3, 3, 2, 0 }, new[] { 4, 3, 3, 3, 3, 1 }, new[] { 4, 4, 3, 3, 3, 2 },
            new[] { 4, 4, 4, 3, 3, 2, 0 }, new[] { 4, 4, 4, 4, 3, 3, 1 }, new[] { 4, 4, 4, 4, 4, 3, 2 },
            new[] { 4, 4, 4, 4, 4, 4, 3 }, new[] { 4, 4, 4, 4, 4, 4, 4 },
        };

        // Paladin and ranger: no 0-level spells, so column 0 is always -1.
        static readonly int[][] HalfCasterPerDay =
        {
            new[] { -1 }, new[] { -1 }, new[] { -1 }, new[] { -1, 0 }, new[] { -1, 0 },
            new[] { -1, 1 }, new[] { -1, 1 }, new[] { -1, 1, 0 }, new[] { -1, 1, 0 }, new[] { -1, 1, 1 },
            new[] { -1, 1, 1, 0 }, new[] { -1, 1, 1, 1 }, new[] { -1, 1, 1, 1 }, new[] { -1, 2, 1, 1, 0 },
            new[] { -1, 2, 1, 1, 1 }, new[] { -1, 2, 2, 1, 1 }, new[] { -1, 2, 2, 2, 1 },
            new[] { -1, 3, 2, 2, 1 }, new[] { -1, 3, 3, 3, 2 }, new[] { -1, 3, 3, 3, 3 },
        };

        public static readonly IReadOnlyList<ClassDef> Classes = new List<ClassDef>
        {
            new ClassDef
            {
                id = "barbarian", name = "Barbarian", hitDie = 12, bab = Progression.Good, fortGood = true, skillPoints = 4,
                classSkills = new[] { "climb", "craft", "handle_animal", "intimidate", "jump", "listen", "ride", "survival", "swim" },
                features = new[] { "Fast movement +10 ft", "Rage", "Illiteracy", "Uncanny dodge (2)", "Trap sense (3)", "Damage reduction (7)" },
            },
            new ClassDef
            {
                id = "bard", name = "Bard", hitDie = 6, bab = Progression.Average, refGood = true, willGood = true, skillPoints = 6,
                classSkills = new[]
                {
                    "appraise", "balance", "bluff", "climb", "concentration", "craft", "decipher_script", "diplomacy",
                    "disguise", "escape_artist", "gather_information", "hide", "jump", "knowledge", "listen",
                    "move_silently", "perform", "profession", "sense_motive", "sleight_of_hand", "speak_language",
                    "spellcraft", "swim", "tumble", "use_magic_device",
                },
                spellcasting = new SpellcastingDef { ability = Ability.Cha, spontaneous = true, perDay = BardPerDay },
                features = new[] { "Bardic music", "Bardic knowledge", "Countersong", "Fascinate", "Inspire courage" },
            },
            new ClassDef
            {
                id = "cleric", name = "Cleric", hitDie = 8, bab = Progression.Average, fortGood = true, willGood = true, skillPoints = 2,
                classSkills = new[]
                {
                    "concentration", "craft", "diplomacy", "heal", "knowledge_arcana", "knowledge_history",
                    "knowledge_religion", "knowledge_the_planes", "profession", "spellcraft",
                },
                spellcasting = new SpellcastingDef { ability = Ability.Wis, domainSlot = true, perDay = DivinePerDay },
                features = new[] { "Turn or rebuke undead", "Two domains", "Spontaneous casting (cure/inflict)" },
            },
            new ClassDef
            {
                id = "druid", name = "Druid", hitDie = 8, bab = Progression.Average, fortGood = true, willGood = true, skillPoints = 4,
                classSkills = new[]
                {
                    "concentration", "craft", "diplomacy", "handle_animal", "heal", "knowledge_nature", "listen",
                    "profession", "ride", "spellcraft", "spot", "survival", "swim",
                },
                spellcasting = new SpellcastingDef { ability = Ability.Wis, perDay = DivinePerDay },
                features = new[] { "Animal companion", "Nature sense", "Wild empathy", "Woodland stride (2)", "Wild shape (5)" },
            },
            new ClassDef
            {
                id = "fighter", name = "Fighter", hitDie = 10, bab = Progression.Good, fortGood = true, skillPoints = 2,
                classSkills = new[] { "climb", "craft", "handle_animal", "intimidate", "jump", "ride", "swim" },
                features = new[] { "Bonus feat at 1st level and every even level" },
            },
            new ClassDef
            {
                id = "monk", name = "Monk", hitDie = 8, bab = Progression.Average, fortGood = true, refGood = true, willGood = true, skillPoints = 4,
                classSkills = new[]
                {
                    "balance", "climb", "concentration", "craft", "diplomacy", "escape_artist", "hide", "jump",
                    "knowledge_arcana", "knowledge_religion", "listen", "move_silently", "perform", "profession",
                    "sense_motive", "spot", "swim", "tumble",
                },
                features = new[] { "AC bonus (Wis) when unarmored", "Flurry of blows", "Unarmed strike", "Evasion (2)", "Fast movement (3)", "Still mind (3)", "Ki strike (4)", "Slow fall (4)" },
            },
            new ClassDef
            {
                id = "paladin", name = "Paladin", hitDie = 10, bab = Progression.Good, fortGood = true, skillPoints = 2,
                classSkills = new[]
                {
                    "concentration", "craft", "diplomacy", "handle_animal", "heal", "knowledge_nobility_and_royalty",
                    "knowledge_religion", "profession", "ride", "sense_motive",
                },
                spellcasting = new SpellcastingDef { ability = Ability.Wis, halfCasterLevel = true, perDay = HalfCasterPerDay },
                features = new[] { "Aura of good", "Detect evil", "Smite evil", "Divine grace (2)", "Lay on hands (2)", "Aura of courage (3)", "Divine health (3)", "Turn undead (4)", "Special mount (5)" },
            },
            new ClassDef
            {
                id = "ranger", name = "Ranger", hitDie = 8, bab = Progression.Good, fortGood = true, refGood = true, skillPoints = 6,
                classSkills = new[]
                {
                    "climb", "concentration", "craft", "handle_animal", "heal", "hide", "jump",
                    "knowledge_dungeoneering", "knowledge_geography", "knowledge_nature", "listen", "move_silently",
                    "profession", "ride", "search", "spot", "survival", "swim", "use_rope",
                },
                spellcasting = new SpellcastingDef { ability = Ability.Wis, halfCasterLevel = true, perDay = HalfCasterPerDay },
                features = new[] { "Favored enemy", "Track", "Wild empathy", "Combat style (2)", "Endurance (3)", "Animal companion (4)" },
            },
            new ClassDef
            {
                id = "rogue", name = "Rogue", hitDie = 6, bab = Progression.Average, refGood = true, skillPoints = 8,
                classSkills = new[]
                {
                    "appraise", "balance", "bluff", "climb", "craft", "decipher_script", "diplomacy", "disable_device",
                    "disguise", "escape_artist", "forgery", "gather_information", "hide", "intimidate", "jump",
                    "knowledge_local", "listen", "move_silently", "open_lock", "perform", "profession", "search",
                    "sense_motive", "sleight_of_hand", "spot", "swim", "tumble", "use_magic_device", "use_rope",
                },
                features = new[] { "Sneak attack +1d6 per 2 levels", "Trapfinding", "Evasion (2)", "Trap sense (3)", "Uncanny dodge (4)" },
            },
            new ClassDef
            {
                id = "sorcerer", name = "Sorcerer", hitDie = 4, bab = Progression.Poor, willGood = true, skillPoints = 2,
                classSkills = new[] { "bluff", "concentration", "craft", "knowledge_arcana", "profession", "spellcraft" },
                spellcasting = new SpellcastingDef { ability = Ability.Cha, spontaneous = true, perDay = SorcererPerDay },
                features = new[] { "Summon familiar" },
            },
            new ClassDef
            {
                id = "wizard", name = "Wizard", hitDie = 4, bab = Progression.Poor, willGood = true, skillPoints = 2,
                classSkills = new[] { "concentration", "craft", "decipher_script", "knowledge", "profession", "spellcraft" },
                spellcasting = new SpellcastingDef { ability = Ability.Int, perDay = WizardPerDay },
                features = new[] { "Summon familiar", "Scribe Scroll", "Bonus feat every 5 levels" },
            },
        };
    }
}

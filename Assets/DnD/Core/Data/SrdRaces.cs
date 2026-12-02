using System.Collections.Generic;

namespace DnD.Core
{
    public static partial class Srd
    {
        static Modifier SkillMod(string skill, int value) =>
            new Modifier(Targets.Skill(skill), BonusType.Racial, value, "Race");

        public static readonly IReadOnlyList<RaceDef> Races = new List<RaceDef>
        {
            new RaceDef
            {
                id = "human", name = "Human", favoredClass = "any", bonusFeat = true, bonusSkillPoints = true,
                traits = new[] { "1 extra feat at 1st level", "4 extra skill points at 1st level, +1 per level after" },
            },
            new RaceDef
            {
                id = "dwarf", name = "Dwarf", speed = 20, favoredClass = "fighter", ignoresEncumbranceSpeed = true,
                abilityAdjustments = new[] { 0, 0, 2, 0, 0, -2 },
                traits = new[]
                {
                    "Darkvision 60 ft", "Stonecunning (+2 Search on unusual stonework)",
                    "Stability: +4 vs bull rush and trip", "+2 on saves vs poison, spells and spell-like effects",
                    "+1 attack vs orcs and goblinoids", "+4 dodge AC vs giants",
                    "+2 Appraise and Craft on stone or metal items",
                    "Speed not reduced by medium/heavy armor or load",
                },
            },
            new RaceDef
            {
                id = "elf", name = "Elf", favoredClass = "wizard",
                abilityAdjustments = new[] { 0, 2, -2, 0, 0, 0 },
                modifiers = new List<Modifier> { SkillMod("listen", 2), SkillMod("search", 2), SkillMod("spot", 2) },
                traits = new[]
                {
                    "Immune to magic sleep; +2 saves vs enchantment", "Low-light vision",
                    "Proficient with longsword, rapier, longbows and shortbows",
                    "Notices secret doors when passing within 5 ft",
                },
            },
            new RaceDef
            {
                id = "gnome", name = "Gnome", size = Size.Small, speed = 20, favoredClass = "bard",
                abilityAdjustments = new[] { -2, 0, 2, 0, 0, 0 },
                modifiers = new List<Modifier> { SkillMod("listen", 2) },
                traits = new[]
                {
                    "Small size: +1 AC, +1 attack, +4 Hide", "Low-light vision",
                    "+2 saves vs illusions", "+1 to DC of your illusion spells",
                    "+1 attack vs kobolds and goblinoids", "+4 dodge AC vs giants",
                    "+2 Craft (alchemy)", "Speak with animals (burrowing mammal) 1/day",
                    "Dancing lights, ghost sound, prestidigitation 1/day each (Cha 10+)",
                },
            },
            new RaceDef
            {
                id = "half-elf", name = "Half-Elf", favoredClass = "any",
                modifiers = new List<Modifier>
                {
                    SkillMod("listen", 1), SkillMod("search", 1), SkillMod("spot", 1),
                    SkillMod("diplomacy", 2), SkillMod("gather_information", 2),
                },
                traits = new[] { "Immune to magic sleep; +2 saves vs enchantment", "Low-light vision", "Elven blood" },
            },
            new RaceDef
            {
                id = "half-orc", name = "Half-Orc", favoredClass = "barbarian",
                abilityAdjustments = new[] { 2, 0, 0, -2, 0, -2 },
                traits = new[] { "Darkvision 60 ft", "Orc blood" },
            },
            new RaceDef
            {
                id = "halfling", name = "Halfling", size = Size.Small, speed = 20, favoredClass = "rogue",
                abilityAdjustments = new[] { -2, 2, 0, 0, 0, 0 },
                modifiers = new List<Modifier>
                {
                    SkillMod("climb", 2), SkillMod("jump", 2), SkillMod("move_silently", 2), SkillMod("listen", 2),
                    new Modifier(Targets.AllSaves, BonusType.Racial, 1, "Race"),
                },
                traits = new[]
                {
                    "Small size: +1 AC, +1 attack, +4 Hide", "+2 morale bonus on saves vs fear",
                    "+1 attack with thrown weapons and slings",
                },
            },
        };
    }
}

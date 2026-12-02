using System.Collections.Generic;

namespace DnD.Core
{
    public static partial class Srd
    {
        static SkillDef S(string id, string name, Ability ability, bool trainedOnly = false, int armorCheck = 0, bool subtype = false) =>
            new SkillDef { id = id, name = name, ability = ability, trainedOnly = trainedOnly, armorCheck = armorCheck, hasSubtype = subtype };

        static SkillDef K(string id, string topic) =>
            new SkillDef { id = "knowledge_" + id, name = $"Knowledge ({topic})", ability = Ability.Int, trainedOnly = true, isKnowledge = true };

        public static readonly IReadOnlyList<SkillDef> Skills = new List<SkillDef>
        {
            S("appraise", "Appraise", Ability.Int),
            S("balance", "Balance", Ability.Dex, armorCheck: 1),
            S("bluff", "Bluff", Ability.Cha),
            S("climb", "Climb", Ability.Str, armorCheck: 1),
            S("concentration", "Concentration", Ability.Con),
            S("craft", "Craft", Ability.Int, subtype: true),
            S("decipher_script", "Decipher Script", Ability.Int, trainedOnly: true),
            S("diplomacy", "Diplomacy", Ability.Cha),
            S("disable_device", "Disable Device", Ability.Int, trainedOnly: true),
            S("disguise", "Disguise", Ability.Cha),
            S("escape_artist", "Escape Artist", Ability.Dex, armorCheck: 1),
            S("forgery", "Forgery", Ability.Int),
            S("gather_information", "Gather Information", Ability.Cha),
            S("handle_animal", "Handle Animal", Ability.Cha, trainedOnly: true),
            S("heal", "Heal", Ability.Wis),
            S("hide", "Hide", Ability.Dex, armorCheck: 1),
            S("intimidate", "Intimidate", Ability.Cha),
            S("jump", "Jump", Ability.Str, armorCheck: 1),
            K("arcana", "arcana"),
            K("architecture_and_engineering", "architecture and engineering"),
            K("dungeoneering", "dungeoneering"),
            K("geography", "geography"),
            K("history", "history"),
            K("local", "local"),
            K("nature", "nature"),
            K("nobility_and_royalty", "nobility and royalty"),
            K("religion", "religion"),
            K("the_planes", "the planes"),
            S("listen", "Listen", Ability.Wis),
            S("move_silently", "Move Silently", Ability.Dex, armorCheck: 1),
            S("open_lock", "Open Lock", Ability.Dex, trainedOnly: true),
            S("perform", "Perform", Ability.Cha, subtype: true),
            S("profession", "Profession", Ability.Wis, trainedOnly: true, subtype: true),
            S("ride", "Ride", Ability.Dex),
            S("search", "Search", Ability.Int),
            S("sense_motive", "Sense Motive", Ability.Wis),
            S("sleight_of_hand", "Sleight of Hand", Ability.Dex, trainedOnly: true, armorCheck: 1),
            S("speak_language", "Speak Language", Ability.None, trainedOnly: true),
            S("spellcraft", "Spellcraft", Ability.Int, trainedOnly: true),
            S("spot", "Spot", Ability.Wis),
            S("survival", "Survival", Ability.Wis),
            S("swim", "Swim", Ability.Str, armorCheck: 2),
            S("tumble", "Tumble", Ability.Dex, trainedOnly: true, armorCheck: 1),
            S("use_magic_device", "Use Magic Device", Ability.Cha, trainedOnly: true),
            S("use_rope", "Use Rope", Ability.Dex),
        };

        /// <summary>
        /// Unconditional +2 synergy bonuses for having 5+ ranks in a skill.
        /// Situational ones (e.g. Survival underground) are left out because they don't apply all the time.
        /// </summary>
        public static readonly IReadOnlyList<SynergyDef> Synergies = new List<SynergyDef>
        {
            new SynergyDef("bluff", "diplomacy"),
            new SynergyDef("bluff", "intimidate"),
            new SynergyDef("bluff", "sleight_of_hand"),
            new SynergyDef("handle_animal", "ride"),
            new SynergyDef("jump", "tumble"),
            new SynergyDef("knowledge_arcana", "spellcraft"),
            new SynergyDef("knowledge_local", "gather_information"),
            new SynergyDef("knowledge_nobility_and_royalty", "diplomacy"),
            new SynergyDef("sense_motive", "diplomacy"),
            new SynergyDef("survival", "knowledge_nature"),
            new SynergyDef("tumble", "balance"),
            new SynergyDef("tumble", "jump"),
        };
    }
}

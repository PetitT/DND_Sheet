using System.Collections.Generic;

namespace DnD.Core
{
    public static partial class Srd
    {
        public const string CustomFeatId = "custom";

        static FeatDef F(string id, string name, string type, string prereq, string benefit,
            FeatParameter parameter = FeatParameter.None, params Modifier[] modifiers) =>
            new FeatDef
            {
                id = id, name = name, type = type, prerequisites = prereq, benefit = benefit,
                parameter = parameter, modifiers = new List<Modifier>(modifiers),
            };

        static FeatDef SkillPair(string id, string name, string a, string b) =>
            F(id, name, "General", "", $"+2 on {SkillName(a)} and {SkillName(b)} checks.", FeatParameter.None,
                new Modifier(Targets.Skill(a), BonusType.Untyped, 2, name),
                new Modifier(Targets.Skill(b), BonusType.Untyped, 2, name));

        static string SkillName(string id)
        {
            foreach (var s in Skills) if (s.id == id) return s.name;
            return id;
        }

        const string G = "General";
        const string Fi = "Fighter";
        const string M = "Metamagic";
        const string IC = "Item Creation";

        // Feats with numeric effects the calculator applies automatically:
        // skill feats, Toughness, Improved Initiative, the save feats, Skill Focus, Dodge,
        // Weapon Focus / Specialization (per weapon) and Weapon Finesse.
        static List<FeatDef> featsCache;

        public static IReadOnlyList<FeatDef> Feats => featsCache ??= BuildFeats();

        static List<FeatDef> BuildFeats() => new List<FeatDef>
        {
            SkillPair("acrobatic", "Acrobatic", "jump", "tumble"),
            SkillPair("agile", "Agile", "balance", "escape_artist"),
            SkillPair("alertness", "Alertness", "listen", "spot"),
            SkillPair("animal_affinity", "Animal Affinity", "handle_animal", "ride"),
            F("armor_proficiency_heavy", "Armor Proficiency (Heavy)", G, "Armor Proficiency (Light, Medium)", "No armor check penalty on attack rolls with heavy armor."),
            F("armor_proficiency_light", "Armor Proficiency (Light)", G, "", "No armor check penalty on attack rolls with light armor."),
            F("armor_proficiency_medium", "Armor Proficiency (Medium)", G, "Armor Proficiency (Light)", "No armor check penalty on attack rolls with medium armor."),
            SkillPair("athletic", "Athletic", "climb", "swim"),
            F("augment_summoning", "Augment Summoning", G, "Spell Focus (conjuration)", "Summoned creatures get +4 Str and +4 Con."),
            F("blind_fight", "Blind-Fight", Fi, "", "Reroll miss chance from concealment; no Dex loss vs invisible attackers."),
            F("brew_potion", "Brew Potion", IC, "Caster level 3rd", "Create potions of spells of 3rd level or lower."),
            F("cleave", "Cleave", Fi, "Str 13, Power Attack", "Extra melee attack after dropping a foe."),
            F("combat_casting", "Combat Casting", G, "", "+4 on Concentration checks to cast defensively or while grappled."),
            F("combat_expertise", "Combat Expertise", Fi, "Int 13", "Trade up to -5 attack for the same bonus to AC."),
            F("combat_reflexes", "Combat Reflexes", Fi, "", "Extra attacks of opportunity equal to Dex bonus; can make them while flat-footed."),
            F("craft_magic_arms_and_armor", "Craft Magic Arms and Armor", IC, "Caster level 5th", "Create magic weapons, armor and shields."),
            F("craft_rod", "Craft Rod", IC, "Caster level 9th", "Create magic rods."),
            F("craft_staff", "Craft Staff", IC, "Caster level 12th", "Create magic staffs."),
            F("craft_wand", "Craft Wand", IC, "Caster level 5th", "Create wands of spells of 4th level or lower."),
            F("craft_wondrous_item", "Craft Wondrous Item", IC, "Caster level 3rd", "Create wondrous items."),
            SkillPair("deceitful", "Deceitful", "disguise", "forgery"),
            F("deflect_arrows", "Deflect Arrows", Fi, "Dex 13, Improved Unarmed Strike", "Deflect one ranged attack per round."),
            SkillPair("deft_hands", "Deft Hands", "sleight_of_hand", "use_rope"),
            F("diehard", "Diehard", G, "Endurance", "Stay conscious and act between -1 and -9 hp."),
            SkillPair("diligent", "Diligent", "appraise", "decipher_script"),
            F("dodge", "Dodge", Fi, "Dex 13", "+1 dodge bonus to AC against one chosen opponent.", FeatParameter.None,
                new Modifier(Targets.AC, BonusType.Dodge, 1, "Dodge")),
            F("empower_spell", "Empower Spell", M, "", "Variable numeric effects x1.5. +2 spell levels."),
            F("endurance", "Endurance", G, "", "+4 on checks and saves to resist nonlethal damage and exhaustion; sleep in light/medium armor."),
            F("enlarge_spell", "Enlarge Spell", M, "", "Double the spell's range. +1 spell level."),
            F("eschew_materials", "Eschew Materials", G, "", "Cast spells without material components worth 1 gp or less."),
            F("exotic_weapon_proficiency", "Exotic Weapon Proficiency", Fi, "Base attack +1", "Proficient with one exotic weapon.", FeatParameter.Weapon),
            F("extend_spell", "Extend Spell", M, "", "Double the spell's duration. +1 spell level."),
            F("extra_turning", "Extra Turning", G, "Turn or rebuke undead", "Four extra turning attempts per day."),
            F("far_shot", "Far Shot", Fi, "Point Blank Shot", "Range increment x1.5 (x2 for thrown weapons)."),
            F("forge_ring", "Forge Ring", IC, "Caster level 12th", "Create magic rings."),
            F("great_cleave", "Great Cleave", Fi, "Str 13, Cleave, Power Attack, base attack +4", "No limit on Cleave attacks per round."),
            F("great_fortitude", "Great Fortitude", G, "", "+2 on Fortitude saves.", FeatParameter.None,
                new Modifier(Targets.Fort, BonusType.Untyped, 2, "Great Fortitude")),
            F("greater_spell_focus", "Greater Spell Focus", G, "Spell Focus in the school", "+1 more to save DCs of the chosen school.", FeatParameter.SpellSchool),
            F("greater_spell_penetration", "Greater Spell Penetration", G, "Spell Penetration", "+2 more on caster level checks to beat spell resistance."),
            F("greater_two_weapon_fighting", "Greater Two-Weapon Fighting", Fi, "Dex 19, Improved TWF, base attack +11", "Third off-hand attack at -10."),
            F("greater_weapon_focus", "Greater Weapon Focus", Fi, "Weapon Focus, fighter 8th", "+1 more attack with the chosen weapon.", FeatParameter.Weapon),
            F("greater_weapon_specialization", "Greater Weapon Specialization", Fi, "Weapon Specialization, fighter 12th", "+2 more damage with the chosen weapon.", FeatParameter.Weapon),
            F("heighten_spell", "Heighten Spell", M, "", "Cast a spell as if it were a higher level."),
            F("improved_bull_rush", "Improved Bull Rush", Fi, "Str 13, Power Attack", "No attack of opportunity; +4 on bull rush."),
            F("improved_counterspell", "Improved Counterspell", G, "", "Counterspell with a higher-level spell of the same school."),
            F("improved_critical", "Improved Critical", Fi, "Proficient with weapon, base attack +8", "Double the threat range of the chosen weapon.", FeatParameter.Weapon),
            F("improved_disarm", "Improved Disarm", Fi, "Int 13, Combat Expertise", "No attack of opportunity; +4 on disarm."),
            F("improved_familiar", "Improved Familiar", G, "Ability to get a familiar", "Choose a more powerful familiar."),
            F("improved_feint", "Improved Feint", Fi, "Int 13, Combat Expertise", "Feint as a move action."),
            F("improved_grapple", "Improved Grapple", Fi, "Dex 13, Improved Unarmed Strike", "No attack of opportunity; +4 on grapple checks.", FeatParameter.None,
                new Modifier(Targets.Grapple, BonusType.Untyped, 4, "Improved Grapple")),
            F("improved_initiative", "Improved Initiative", Fi, "", "+4 on initiative.", FeatParameter.None,
                new Modifier(Targets.Initiative, BonusType.Untyped, 4, "Improved Initiative")),
            F("improved_overrun", "Improved Overrun", Fi, "Str 13, Power Attack", "Target can't avoid you; +4 on overrun."),
            F("improved_precise_shot", "Improved Precise Shot", Fi, "Dex 19, Point Blank Shot, Precise Shot, base attack +11", "Ignore cover and concealment short of total."),
            F("improved_shield_bash", "Improved Shield Bash", Fi, "Shield Proficiency", "Keep shield AC when shield bashing."),
            F("improved_sunder", "Improved Sunder", Fi, "Str 13, Power Attack", "No attack of opportunity; +4 on sunder."),
            F("improved_trip", "Improved Trip", Fi, "Int 13, Combat Expertise", "No attack of opportunity; +4 on trip; free attack after tripping."),
            F("improved_turning", "Improved Turning", G, "Turn or rebuke undead", "Turn as if one level higher."),
            F("improved_two_weapon_fighting", "Improved Two-Weapon Fighting", Fi, "Dex 17, TWF, base attack +6", "Second off-hand attack at -5."),
            F("improved_unarmed_strike", "Improved Unarmed Strike", Fi, "", "Armed when unarmed; lethal or nonlethal damage."),
            SkillPair("investigator", "Investigator", "gather_information", "search"),
            F("iron_will", "Iron Will", G, "", "+2 on Will saves.", FeatParameter.None,
                new Modifier(Targets.Will, BonusType.Untyped, 2, "Iron Will")),
            F("leadership", "Leadership", G, "Character level 6th", "Attract a cohort and followers."),
            F("lightning_reflexes", "Lightning Reflexes", G, "", "+2 on Reflex saves.", FeatParameter.None,
                new Modifier(Targets.Ref, BonusType.Untyped, 2, "Lightning Reflexes")),
            SkillPair("magical_aptitude", "Magical Aptitude", "spellcraft", "use_magic_device"),
            F("manyshot", "Manyshot", Fi, "Dex 17, Point Blank Shot, Rapid Shot, base attack +6", "Fire two or more arrows as a standard action."),
            F("martial_weapon_proficiency", "Martial Weapon Proficiency", G, "", "Proficient with one martial weapon.", FeatParameter.Weapon),
            F("maximize_spell", "Maximize Spell", M, "", "Variable numeric effects are maximized. +3 spell levels."),
            F("mobility", "Mobility", Fi, "Dex 13, Dodge", "+4 dodge AC against attacks of opportunity from movement."),
            F("mounted_archery", "Mounted Archery", Fi, "Ride 1 rank, Mounted Combat", "Halve the penalty for ranged attacks while mounted."),
            F("mounted_combat", "Mounted Combat", Fi, "Ride 1 rank", "Ride check to negate a hit on your mount once per round."),
            F("natural_spell", "Natural Spell", G, "Wis 13, wild shape", "Cast spells while in wild shape."),
            SkillPair("negotiator", "Negotiator", "diplomacy", "sense_motive"),
            SkillPair("nimble_fingers", "Nimble Fingers", "disable_device", "open_lock"),
            SkillPair("persuasive", "Persuasive", "bluff", "intimidate"),
            F("point_blank_shot", "Point Blank Shot", Fi, "", "+1 attack and damage with ranged weapons within 30 ft."),
            F("power_attack", "Power Attack", Fi, "Str 13", "Trade melee attack bonus for damage (x2 with two-handed weapons)."),
            F("precise_shot", "Precise Shot", Fi, "Point Blank Shot", "No -4 penalty for shooting into melee."),
            F("quick_draw", "Quick Draw", Fi, "Base attack +1", "Draw a weapon as a free action."),
            F("quicken_spell", "Quicken Spell", M, "", "Cast as a swift (free) action. +4 spell levels."),
            F("rapid_reload", "Rapid Reload", Fi, "Weapon Proficiency (crossbow)", "Reload a crossbow faster.", FeatParameter.Weapon),
            F("rapid_shot", "Rapid Shot", Fi, "Dex 13, Point Blank Shot", "One extra ranged attack per round, all at -2."),
            F("ride_by_attack", "Ride-By Attack", Fi, "Ride 1 rank, Mounted Combat", "Move before and after a mounted charge."),
            F("run", "Run", G, "", "Run at x5 speed (x4 in heavy armor); +4 on running jumps."),
            F("scribe_scroll", "Scribe Scroll", IC, "Caster level 1st", "Create scrolls."),
            SkillPair("self_sufficient", "Self-Sufficient", "heal", "survival"),
            F("shield_proficiency", "Shield Proficiency", G, "", "Use shields without attack penalties."),
            F("shot_on_the_run", "Shot on the Run", Fi, "Dex 13, Dodge, Mobility, Point Blank Shot, base attack +4", "Move before and after a ranged attack."),
            F("silent_spell", "Silent Spell", M, "", "Cast without verbal components. +1 spell level."),
            F("simple_weapon_proficiency", "Simple Weapon Proficiency", G, "", "Proficient with all simple weapons."),
            F("skill_focus", "Skill Focus", G, "", "+3 on checks with the chosen skill.", FeatParameter.Skill),
            F("snatch_arrows", "Snatch Arrows", Fi, "Dex 15, Deflect Arrows, Improved Unarmed Strike", "Catch deflected arrows and throw them back."),
            F("spell_focus", "Spell Focus", G, "", "+1 to save DCs of spells from the chosen school.", FeatParameter.SpellSchool),
            F("spell_mastery", "Spell Mastery", G, "Wizard level 1st", "Prepare some spells without a spellbook.", FeatParameter.Text),
            F("spell_penetration", "Spell Penetration", G, "", "+2 on caster level checks to beat spell resistance."),
            F("spirited_charge", "Spirited Charge", Fi, "Ride 1 rank, Mounted Combat, Ride-By Attack", "Double damage on mounted charges (x3 with lances)."),
            F("spring_attack", "Spring Attack", Fi, "Dex 13, Dodge, Mobility, base attack +4", "Move before and after a melee attack."),
            SkillPair("stealthy", "Stealthy", "hide", "move_silently"),
            F("still_spell", "Still Spell", M, "", "Cast without somatic components. +1 spell level."),
            F("stunning_fist", "Stunning Fist", Fi, "Dex 13, Wis 13, Improved Unarmed Strike, base attack +8", "Stun a foe with an unarmed attack."),
            F("toughness", "Toughness", G, "", "+3 hit points.", FeatParameter.None,
                new Modifier(Targets.HP, BonusType.Untyped, 3, "Toughness")),
            F("tower_shield_proficiency", "Tower Shield Proficiency", G, "Shield Proficiency", "Use a tower shield without attack penalties."),
            F("track", "Track", G, "", "Use Survival to follow tracks."),
            F("trample", "Trample", Fi, "Ride 1 rank, Mounted Combat", "Mounted overrun can't be avoided; mount gets a hoof attack."),
            F("two_weapon_defense", "Two-Weapon Defense", Fi, "Dex 15, Two-Weapon Fighting", "+1 shield bonus to AC when wielding two weapons."),
            F("two_weapon_fighting", "Two-Weapon Fighting", Fi, "Dex 15", "Reduce two-weapon penalties by 2 (main) and 6 (off hand)."),
            F("weapon_finesse", "Weapon Finesse", Fi, "Base attack +1", "Use Dex instead of Str for attacks with light weapons, rapier, whip, spiked chain."),
            F("weapon_focus", "Weapon Focus", Fi, "Proficient with weapon, base attack +1", "+1 attack with the chosen weapon.", FeatParameter.Weapon),
            F("weapon_specialization", "Weapon Specialization", Fi, "Weapon Focus, fighter 4th", "+2 damage with the chosen weapon.", FeatParameter.Weapon),
            F("whirlwind_attack", "Whirlwind Attack", Fi, "Dex 13, Int 13, Combat Expertise, Dodge, Mobility, Spring Attack, base attack +4", "One melee attack against every adjacent foe."),
            F("widen_spell", "Widen Spell", M, "", "Double the spell's area. +3 spell levels."),
        };
    }
}

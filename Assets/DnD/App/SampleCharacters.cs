using System.Collections.Generic;
using DnD.Core;

namespace DnD.App
{
    /// <summary>Ready-made characters to try the app with (offered on the empty character list).</summary>
    public static class SampleCharacters
    {
        public static List<Character> Create()
        {
            var fighter = CharacterFactory.Create("Valeros", "human", "fighter");
            fighter.abilityScores = new[] { 17, 13, 14, 10, 12, 8 };
            fighter.maxHp = 47;
            fighter.currentHp = 38;
            fighter.classes[0].levels = 5;
            fighter.experience = 10500;
            fighter.alignment = "Neutral Good";
            fighter.skills.Add(new SkillRank("climb", 4));
            fighter.skills.Add(new SkillRank("intimidate", 4));
            fighter.skills.Add(new SkillRank("ride", 4));
            fighter.skills.Add(new SkillRank("swim", 4));
            fighter.skills.Add(new SkillRank("spot", 2));
            foreach (var id in new[] { "power_attack", "cleave", "improved_initiative", "toughness" })
                fighter.feats.Add(new FeatEntry(id));
            fighter.feats.Add(new FeatEntry("weapon_focus", "Longsword"));
            fighter.feats.Add(new FeatEntry("weapon_specialization", "Longsword"));
            var sword = fighter.inventory.Find(i => i.name == "Longsword");
            if (sword != null)
            {
                sword.name = "Longsword +1";
                sword.enhancement = 1;
            }
            fighter.inventory.Add(ItemFactory.FromWeapon(Srd.FindWeapon("Longbow, composite"), Size.Medium));
            fighter.inventory.Add(ItemFactory.FromGear(Srd.FindGear("Arrows (20)")));
            fighter.inventory.Add(ItemFactory.FromGear(Srd.FindGear("Potion of cure light wounds")));
            fighter.money.gp = 340;
            fighter.customModifiers.Add(new Modifier(Targets.Attack, BonusType.Morale, 1, "Bless") { active = false });

            var rogue = CharacterFactory.Create("Lidda", "halfling", "rogue");
            rogue.abilityScores = new[] { 8, 18, 12, 14, 10, 12 };
            rogue.maxHp = 17;
            rogue.currentHp = 17;
            rogue.classes[0].levels = 3;
            rogue.experience = 3200;
            rogue.alignment = "Chaotic Neutral";
            foreach (var (id, ranks) in new[] { ("hide", 6f), ("move_silently", 6f), ("open_lock", 6f), ("disable_device", 6f), ("search", 6f), ("spot", 6f), ("tumble", 6f), ("bluff", 5f), ("sleight_of_hand", 3f) })
                rogue.skills.Add(new SkillRank(id, ranks));
            rogue.feats.Add(new FeatEntry("weapon_finesse"));
            rogue.feats.Add(new FeatEntry("dodge"));
            rogue.inventory.Add(ItemFactory.FromWeapon(Srd.FindWeapon("Crossbow, light"), Size.Small));
            rogue.inventory.Add(ItemFactory.FromGear(Srd.FindGear("Thieves' tools, masterwork")));
            rogue.money.gp = 85;

            var wizard = CharacterFactory.Create("Mialee", "elf", "wizard");
            wizard.abilityScores = new[] { 8, 16, 11, 17, 12, 10 };
            wizard.maxHp = 13;
            wizard.currentHp = 13;
            wizard.classes[0].levels = 4;
            wizard.experience = 6800;
            wizard.alignment = "Neutral Good";
            wizard.skills.Add(new SkillRank("concentration", 7));
            wizard.skills.Add(new SkillRank("spellcraft", 7));
            wizard.skills.Add(new SkillRank("knowledge_arcana", 7));
            wizard.skills.Add(new SkillRank("decipher_script", 4));
            wizard.feats.Add(new FeatEntry("scribe_scroll"));
            wizard.feats.Add(new FeatEntry("improved_initiative"));
            wizard.feats.Add(new FeatEntry("spell_focus", "Evocation"));
            var ring = new InventoryItem { name = "Ring of protection +1", kind = ItemKind.Magic, equipped = true, costGp = 2000 };
            ring.modifiers.Add(new Modifier(Targets.AC, BonusType.Deflection, 1));
            wizard.inventory.Add(ring);
            wizard.inventory.Add(ItemFactory.FromGear(Srd.FindGear("Spellbook, wizard's (blank)")));
            wizard.inventory.Add(ItemFactory.FromGear(Srd.FindGear("Spell component pouch")));
            foreach (var (name, level, prepared) in new[]
            {
                ("Detect Magic", 0, 2), ("Light", 0, 1), ("Ray of Frost", 0, 1),
                ("Magic Missile", 1, 2), ("Mage Armor", 1, 1), ("Shield", 1, 1),
                ("Scorching Ray", 2, 1), ("Invisibility", 2, 1), ("Web", 2, 1),
            })
                wizard.spells.Add(new SpellEntry { name = name, level = level, prepared = prepared, classId = "wizard" });
            wizard.spells[3].cast = 1;
            wizard.spellSlotsUsed.Add(new SlotUsage { classId = "wizard", level = 1, used = 1 });
            wizard.customModifiers.Add(new Modifier(Targets.AC, BonusType.Armor, 4, "Mage Armor"));

            return new List<Character> { fighter, rogue, wizard };
        }
    }
}

using System.Linq;
using DnD.Core;
using NUnit.Framework;

namespace DnD.Tests
{
    public class CharacterCalculatorTests
    {
        static Character Make(string race, string cls, int level, int str = 10, int dex = 10, int con = 10, int intel = 10, int wis = 10, int cha = 10)
        {
            var c = new Character { raceId = race };
            c.abilityBase = new[] { str, dex, con, intel, wis, cha };
            c.classes.Add(new ClassLevel(cls, level));
            c.experience = Srd.ExperienceForLevel(level);
            return c;
        }

        static void Equip(Character c, string name)
        {
            var size = Srd.RaceOrDefault(c.raceId).size;
            var w = Srd.FindWeapon(name);
            var item = w != null ? ItemFactory.FromWeapon(w, size) : ItemFactory.FromArmor(Srd.FindArmor(name), size);
            item.equipped = true;
            c.inventory.Add(item);
        }

        static SkillResult Skill(CharacterSheet s, string id) => s.skills.First(x => x.def.id == id);

        [Test]
        public void HumanFighterStartingCharacter()
        {
            var c = CharacterFactory.Create("Valeros", "human", "fighter");
            c.abilityBase = new[] { 16, 14, 14, 10, 12, 8 };
            var s = CharacterCalculator.Calculate(c);

            // Chainmail +5, heavy steel shield +2, Dex +2 (chainmail max Dex is 2).
            Assert.That(s.ac.Total, Is.EqualTo(19));
            Assert.That(s.touchAc.Total, Is.EqualTo(12));
            Assert.That(s.flatFootedAc.Total, Is.EqualTo(17));
            Assert.That(s.armorCheckPenalty, Is.EqualTo(-7));
            Assert.That(s.speed.Total, Is.EqualTo(20), "medium armor slows to 20 ft");
            Assert.That(s.maxHp.Total, Is.EqualTo(12), "d10 max + Con 2");
            Assert.That(s.fortitude.Total, Is.EqualTo(4));
            Assert.That(s.reflex.Total, Is.EqualTo(2));
            Assert.That(s.will.Total, Is.EqualTo(1));
            Assert.That(s.meleeAttack.Total, Is.EqualTo(4));
            Assert.That(s.initiative.Total, Is.EqualTo(2));
            Assert.That(s.skillPointsTotal, Is.EqualTo(12), "(2 + 0 Int + 1 human) x 4");
            Assert.That(s.featsAvailable, Is.EqualTo(3), "1st level + human + fighter bonus");

            var longsword = s.attacks.First(a => a.name == "Longsword");
            Assert.That(longsword.attackText, Is.EqualTo("+4"));
            Assert.That(longsword.damageText, Is.EqualTo("1d8+3"));
            Assert.That(longsword.critical, Is.EqualTo("19-20/x2"));

            // 40 chainmail + 15 shield + 4 sword + 2 backpack + 5 bedroll + 4 waterskin + 4 rations + 2 (100 coins)
            Assert.That(s.carriedWeight, Is.EqualTo(76f).Within(0.01f));
            Assert.That(s.load, Is.EqualTo(LoadCategory.Light), "Str 16 light load is up to 76 lb");
            Assert.That(Skill(s, "climb").Total, Is.EqualTo(3 - 7));
            Assert.That(Skill(s, "swim").Total, Is.EqualTo(3 - 14), "Swim takes double armor check penalty");
        }

        [Test]
        public void HalflingRogueGetsSizeAndRacialBonuses()
        {
            var c = Make("halfling", "rogue", 1, str: 10, dex: 15, wis: 10);
            var s = CharacterCalculator.Calculate(c);

            Assert.That(s.Score(Ability.Dex), Is.EqualTo(17));
            Assert.That(s.Score(Ability.Str), Is.EqualTo(8));
            Assert.That(s.ac.Total, Is.EqualTo(10 + 3 + 1));
            Assert.That(s.meleeAttack.Total, Is.EqualTo(0 - 1 + 1));
            Assert.That(s.reflex.Total, Is.EqualTo(2 + 3 + 1));
            Assert.That(s.will.Total, Is.EqualTo(1));
            Assert.That(Skill(s, "hide").Total, Is.EqualTo(3 + 4));
            Assert.That(Skill(s, "move_silently").Total, Is.EqualTo(3 + 2));
            Assert.That(s.speed.Total, Is.EqualTo(20));
            Assert.That(s.grapple.Total, Is.EqualTo(-1 - 4));
        }

        [Test]
        public void MulticlassAddsBaseAttackAndSavesPerClass()
        {
            var c = Make("human", "fighter", 4);
            c.classes.Add(new ClassLevel("wizard", 2));
            var s = CharacterCalculator.Calculate(c);

            Assert.That(s.level, Is.EqualTo(6));
            Assert.That(s.baseAttack.Total, Is.EqualTo(4 + 1));
            Assert.That(s.fortitude.Total, Is.EqualTo(4 + 0));
            Assert.That(s.will.Total, Is.EqualTo(1 + 3));
            Assert.That(s.ClassSummary, Is.EqualTo("Fighter 4 / Wizard 2"));
        }

        [Test]
        public void IterativeAttacks()
        {
            var c = Make("human", "fighter", 16, str: 10);
            var s = CharacterCalculator.Calculate(c);
            Assert.That(s.IterativeText(s.meleeAttack.Total), Is.EqualTo("+16/+11/+6/+1"));

            c.classes[0].levels = 11;
            s = CharacterCalculator.Calculate(c);
            Assert.That(s.IterativeText(s.meleeAttack.Total), Is.EqualTo("+11/+6/+1"));
        }

        [Test]
        public void ArmorCapsDexterityBonus()
        {
            var c = Make("human", "fighter", 1, dex: 18);
            Equip(c, "Full plate");
            var s = CharacterCalculator.Calculate(c);
            Assert.That(s.maxDexBonus, Is.EqualTo(1));
            Assert.That(s.ac.Total, Is.EqualTo(10 + 8 + 1));
            Assert.That(s.touchAc.Total, Is.EqualTo(11));
        }

        [Test]
        public void MediumLoadSlowsAndPenalizes()
        {
            var c = Make("human", "rogue", 1, str: 10, dex: 18);
            c.inventory.Add(new InventoryItem { name = "Rocks", weight = 50 });
            var s = CharacterCalculator.Calculate(c);

            Assert.That(s.load, Is.EqualTo(LoadCategory.Medium));
            Assert.That(s.speed.Total, Is.EqualTo(20));
            Assert.That(s.maxDexBonus, Is.EqualTo(3));
            Assert.That(s.ac.Total, Is.EqualTo(13));
            Assert.That(s.armorCheckPenalty, Is.EqualTo(-3));
        }

        [Test]
        public void DwarvesKeepTheirSpeedInHeavyArmor()
        {
            var c = Make("dwarf", "fighter", 1);
            Equip(c, "Full plate");
            var s = CharacterCalculator.Calculate(c);
            Assert.That(s.speed.Total, Is.EqualTo(20));
        }

        [Test]
        public void SkillPointsCostDoubleForCrossClassSkills()
        {
            var c = Make("human", "fighter", 1);
            c.skills.Add(new SkillRank("climb", 4));
            c.skills.Add(new SkillRank("spot", 2));
            var s = CharacterCalculator.Calculate(c);

            Assert.That(s.skillPointsSpent, Is.EqualTo(4 + 4));
            Assert.That(Skill(s, "climb").classSkill, Is.True);
            Assert.That(Skill(s, "spot").classSkill, Is.False);
            Assert.That(Skill(s, "spot").maxRanks, Is.EqualTo(2f));
        }

        [Test]
        public void SynergyBonusAtFiveRanks()
        {
            var c = Make("human", "rogue", 3, cha: 10);
            c.skills.Add(new SkillRank("bluff", 5));
            var s = CharacterCalculator.Calculate(c);
            Assert.That(Skill(s, "diplomacy").Total, Is.EqualTo(2));
            Assert.That(Skill(s, "intimidate").Total, Is.EqualTo(2));
        }

        [Test]
        public void TrainedOnlySkillsNeedRanks()
        {
            var c = Make("human", "rogue", 1);
            var s = CharacterCalculator.Calculate(c);
            Assert.That(Skill(s, "open_lock").usable, Is.False);
            c.skills.Add(new SkillRank("open_lock", 1));
            s = CharacterCalculator.Calculate(c);
            Assert.That(Skill(s, "open_lock").usable, Is.True);
        }

        [Test]
        public void FeatsApplyTheirBonuses()
        {
            var c = Make("human", "fighter", 1, con: 10);
            c.feats.Add(new FeatEntry("toughness"));
            c.feats.Add(new FeatEntry("improved_initiative"));
            c.feats.Add(new FeatEntry("skill_focus", "climb"));
            c.feats.Add(new FeatEntry("alertness"));
            c.feats.Add(new FeatEntry("weapon_focus", "Longsword"));
            Equip(c, "Longsword");
            var s = CharacterCalculator.Calculate(c);

            Assert.That(s.maxHp.Total, Is.EqualTo(10 + 3));
            Assert.That(s.initiative.Total, Is.EqualTo(4));
            Assert.That(Skill(s, "climb").Total, Is.EqualTo(3));
            Assert.That(Skill(s, "spot").Total, Is.EqualTo(2));
            Assert.That(s.attacks.First().attackText, Is.EqualTo("+2"));
        }

        [Test]
        public void WeaponFinesseUsesDexterity()
        {
            var c = Make("human", "rogue", 1, str: 10, dex: 16);
            Equip(c, "Rapier");
            var s = CharacterCalculator.Calculate(c);
            Assert.That(s.attacks.First().attackText, Is.EqualTo("+0"));

            c.feats.Add(new FeatEntry("weapon_finesse"));
            s = CharacterCalculator.Calculate(c);
            Assert.That(s.attacks.First().attackText, Is.EqualTo("+3"));
            Assert.That(s.attacks.First().damageText, Is.EqualTo("1d6"), "finesse doesn't add Dex to damage");
        }

        [Test]
        public void TwoHandedWeaponsAddOneAndAHalfStrength()
        {
            var c = Make("human", "fighter", 1, str: 16);
            Equip(c, "Greatsword");
            var s = CharacterCalculator.Calculate(c);
            Assert.That(s.attacks.First().damageText, Is.EqualTo("2d6+4"));
        }

        [Test]
        public void ThrowableMeleeWeaponsGetASecondRangedLine()
        {
            var c = Make("human", "fighter", 1, str: 14, dex: 12);
            Equip(c, "Dagger");
            var s = CharacterCalculator.Calculate(c);
            Assert.That(s.attacks.Count, Is.EqualTo(2));
            var thrown = s.attacks[1];
            Assert.That(thrown.ranged, Is.True);
            Assert.That(thrown.attackText, Is.EqualTo("+2"));
            Assert.That(thrown.damageText, Is.EqualTo("1d4+2"));
        }

        [Test]
        public void UnarmedStrikeWhenNoWeaponEquipped()
        {
            var c = Make("human", "monk", 1);
            var s = CharacterCalculator.Calculate(c);
            Assert.That(s.attacks.Single().name, Is.EqualTo("Unarmed strike"));
        }

        [Test]
        public void MonkAddsWisdomToUnarmoredAcAndMovesFaster()
        {
            var c = Make("human", "monk", 5, dex: 14, wis: 14);
            var s = CharacterCalculator.Calculate(c);
            Assert.That(s.ac.Total, Is.EqualTo(10 + 2 + 2 + 1));
            Assert.That(s.touchAc.Total, Is.EqualTo(15));
            Assert.That(s.speed.Total, Is.EqualTo(40));

            Equip(c, "Leather");
            s = CharacterCalculator.Calculate(c);
            Assert.That(s.ac.Total, Is.EqualTo(10 + 2 + 2), "monk bonus is lost in armor");
        }

        [Test]
        public void PaladinDivineGrace()
        {
            var c = Make("human", "paladin", 2, cha: 14);
            var s = CharacterCalculator.Calculate(c);
            Assert.That(s.will.Total, Is.EqualTo(0 + 0 + 2));
        }

        [Test]
        public void HitPointsWithConPenaltyNeverDropBelowOnePerLevel()
        {
            var c = Make("human", "wizard", 2, con: 6);
            var s = CharacterCalculator.Calculate(c);
            Assert.That(s.maxHp.Total, Is.EqualTo((4 - 2) + (3 - 2)));

            c.abilityBase[(int)Ability.Con] = 3;
            s = CharacterCalculator.Calculate(c);
            Assert.That(s.maxHp.Total, Is.EqualTo(2));
        }

        [Test]
        public void RolledHitPointsOverrideAverage()
        {
            var c = Make("human", "fighter", 3, con: 14);
            c.hitDiceRolledTotal = 10 + 7 + 3;
            var s = CharacterCalculator.Calculate(c);
            Assert.That(s.maxHp.Total, Is.EqualTo(20 + 6));
        }

        [Test]
        public void CurrentHitPoints()
        {
            var c = Make("human", "fighter", 1, con: 10);
            c.damageTaken = 4;
            c.temporaryHp = 2;
            var s = CharacterCalculator.Calculate(c);
            Assert.That(s.CurrentHp, Is.EqualTo(10 - 4 + 2));
        }

        [Test]
        public void WizardSpellsPerDayIncludeBonusSpells()
        {
            var c = Make("human", "wizard", 1, intel: 16);
            var s = CharacterCalculator.Calculate(c);
            var wiz = s.casters.Single();
            Assert.That(wiz.levels[0].Total, Is.EqualTo(3));
            Assert.That(wiz.levels[1].Total, Is.EqualTo(2));
            Assert.That(wiz.levels[1].saveDc, Is.EqualTo(14));
        }

        [Test]
        public void ClericGetsDomainSlot()
        {
            var c = Make("human", "cleric", 1, wis: 15);
            var s = CharacterCalculator.Calculate(c);
            var cleric = s.casters.Single();
            Assert.That(cleric.levels[1].Total, Is.EqualTo(1 + 1 + 1));
        }

        [Test]
        public void PaladinCastsFromFourthLevelAtHalfCasterLevel()
        {
            var c = Make("human", "paladin", 3, wis: 12);
            Assert.That(CharacterCalculator.Calculate(c).casters, Is.Empty);

            c.classes[0].levels = 4;
            var s = CharacterCalculator.Calculate(c);
            var pal = s.casters.Single();
            Assert.That(pal.casterLevel, Is.EqualTo(2));
            Assert.That(pal.levels.Single().Total, Is.EqualTo(1), "0 base + 1 bonus from Wis 12");
        }

        [Test]
        public void LowCastingAbilityBlocksSpellLevel()
        {
            var c = Make("human", "wizard", 3, intel: 11);
            var s = CharacterCalculator.Calculate(c);
            var lvl2 = s.casters.Single().levels.First(l => l.level == 2);
            Assert.That(lvl2.abilityTooLow, Is.True);
            Assert.That(lvl2.Total, Is.EqualTo(0));
        }

        [Test]
        public void ItemModifiersOnlyApplyWhenEquipped()
        {
            var c = Make("human", "fighter", 1);
            var ring = new InventoryItem { name = "Ring of protection +2", kind = ItemKind.Magic };
            ring.modifiers.Add(new Modifier(Targets.AC, BonusType.Deflection, 2));
            c.inventory.Add(ring);
            Assert.That(CharacterCalculator.Calculate(c).ac.Total, Is.EqualTo(10));

            ring.equipped = true;
            var s = CharacterCalculator.Calculate(c);
            Assert.That(s.ac.Total, Is.EqualTo(12));
            Assert.That(s.touchAc.Total, Is.EqualTo(12), "deflection applies to touch AC");
            Assert.That(s.ac.Explain(), Does.Contain("Ring of protection +2 (deflection)"));
        }

        [Test]
        public void WarningsForOverspending()
        {
            var c = Make("human", "fighter", 1);
            c.skills.Add(new SkillRank("climb", 6));
            c.abilityIncreases[0] = 1;
            var s = CharacterCalculator.Calculate(c);
            Assert.That(s.warnings, Has.Some.Contains("Climb"));
            Assert.That(s.warnings, Has.Some.Contains("ability increases"));
        }

        [Test]
        public void EnsureValidRepairsMissingData()
        {
            var c = new Character { abilityBase = null, skills = null, money = null, inventory = null };
            c.EnsureValid();
            Assert.That(c.abilityBase, Is.EqualTo(new[] { 10, 10, 10, 10, 10, 10 }));
            Assert.That(c.skills, Is.Not.Null);
            Assert.That(c.money, Is.Not.Null);
            Assert.DoesNotThrow(() => CharacterCalculator.Calculate(c));
        }

        [Test]
        public void EveryClassCalculatesFromLevelOneToTwenty()
        {
            foreach (var cls in Srd.Classes)
            foreach (var race in Srd.Races)
            {
                var c = CharacterFactory.Create("Test", race.id, cls.id);
                for (int level = 1; level <= 20; level++)
                {
                    c.classes[0].levels = level;
                    Assert.DoesNotThrow(() => CharacterCalculator.Calculate(c), $"{race.id} {cls.id} {level}");
                }
            }
        }

        [Test]
        public void SrdDataIsConsistent()
        {
            foreach (var cls in Srd.Classes)
            {
                foreach (var skill in cls.classSkills)
                    Assert.That(skill == "knowledge" || Srd.FindSkill(skill) != null, $"{cls.id}: unknown skill {skill}");
                if (cls.spellcasting != null)
                    Assert.That(cls.spellcasting.perDay.Length, Is.EqualTo(20), cls.id);
            }
            foreach (var race in Srd.Races)
            foreach (var m in race.modifiers)
                if (m.target.StartsWith(Targets.SkillPrefix))
                    Assert.That(Srd.FindSkill(m.target.Substring(Targets.SkillPrefix.Length)), Is.Not.Null, m.target);
            foreach (var feat in Srd.Feats)
            foreach (var m in feat.modifiers)
                if (m.target.StartsWith(Targets.SkillPrefix))
                    Assert.That(Srd.FindSkill(m.target.Substring(Targets.SkillPrefix.Length)), Is.Not.Null, m.target);
            foreach (var syn in Srd.Synergies)
            {
                Assert.That(Srd.FindSkill(syn.fromSkill), Is.Not.Null, syn.fromSkill);
                Assert.That(Srd.FindSkill(syn.toSkill), Is.Not.Null, syn.toSkill);
            }
        }
    }
}

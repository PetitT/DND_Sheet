using DnD.Core;
using NUnit.Framework;

namespace DnD.Tests
{
    public class RulesTests
    {
        [TestCase(1, -5)]
        [TestCase(3, -4)]
        [TestCase(8, -1)]
        [TestCase(9, -1)]
        [TestCase(10, 0)]
        [TestCase(11, 0)]
        [TestCase(12, 1)]
        [TestCase(18, 4)]
        [TestCase(25, 7)]
        public void AbilityModifier(int score, int expected)
        {
            Assert.That(Srd.AbilityModifier(score), Is.EqualTo(expected));
        }

        [TestCase(true, 1, 2)]
        [TestCase(true, 4, 4)]
        [TestCase(true, 20, 12)]
        [TestCase(false, 1, 0)]
        [TestCase(false, 3, 1)]
        [TestCase(false, 20, 6)]
        public void BaseSaves(bool good, int level, int expected)
        {
            Assert.That(ClassInfo.BaseSave(good, level), Is.EqualTo(expected));
        }

        [TestCase(Progression.Good, 7, 7)]
        [TestCase(Progression.Average, 4, 3)]
        [TestCase(Progression.Average, 20, 15)]
        [TestCase(Progression.Poor, 5, 2)]
        [TestCase(Progression.Poor, 20, 10)]
        public void BaseAttackProgressions(Progression p, int level, int expected)
        {
            Assert.That(ClassInfo.BaseAttackFor(p, level), Is.EqualTo(expected));
        }

        [TestCase(1, 0)]
        [TestCase(2, 1000)]
        [TestCase(3, 3000)]
        [TestCase(4, 6000)]
        [TestCase(20, 190000)]
        public void ExperienceTable(int level, int xp)
        {
            Assert.That(Srd.ExperienceForLevel(level), Is.EqualTo(xp));
        }

        [TestCase(20, 15)]
        [TestCase(30, 20)]
        [TestCase(40, 30)]
        [TestCase(60, 40)]
        public void ReducedSpeed(int speed, int expected)
        {
            Assert.That(Srd.ReducedSpeed(speed), Is.EqualTo(expected));
        }

        [Test]
        public void CarryingCapacity()
        {
            var (light, medium, heavy) = Srd.CarryingCapacity(10, Size.Medium);
            Assert.That((light, medium, heavy), Is.EqualTo((33f, 66f, 100f)));

            // Above 29: x4 for every 10 points.
            Assert.That(Srd.CarryingCapacity(30, Size.Medium).heavy, Is.EqualTo(1600f));

            // Small creatures carry 3/4.
            Assert.That(Srd.CarryingCapacity(10, Size.Small).heavy, Is.EqualTo(75f));
        }

        [TestCase("x3", "19-20/x3")]
        [TestCase("19-20/x2", "17-20/x2")]
        [TestCase("18-20/x2", "15-20/x2")]
        [TestCase("x4", "19-20/x4")]
        public void ImprovedCriticalDoublesThreatRange(string crit, string expected)
        {
            Assert.That(CharacterCalculator.ImprovedCritical(crit), Is.EqualTo(expected));
        }

        [Test]
        public void SameTypeBonusesDontStackButDodgeAndPenaltiesDo()
        {
            var pool = new ModifierPool();
            pool.Add(new Modifier(Targets.Str, BonusType.Enhancement, 2, "Bull's strength"));
            pool.Add(new Modifier(Targets.Str, BonusType.Enhancement, 4, "Belt of giant strength"));
            pool.Add(new Modifier(Targets.Str, BonusType.Untyped, -2, "Ray of enfeeblement"));
            pool.Add(new Modifier(Targets.Str, BonusType.Untyped, -1, "Fatigue"));
            Assert.That(pool.Get(Targets.Str).Total, Is.EqualTo(4 - 2 - 1));

            pool.Add(new Modifier(Targets.AC, BonusType.Dodge, 1, "Dodge"));
            pool.Add(new Modifier(Targets.AC, BonusType.Dodge, 1, "Haste"));
            pool.Add(new Modifier(Targets.AC, BonusType.Deflection, 2, "Ring"));
            pool.Add(new Modifier(Targets.AC, BonusType.Deflection, 1, "Shield of faith"));
            Assert.That(pool.Get(Targets.AC).Total, Is.EqualTo(4));
        }

        [Test]
        public void InactiveModifiersAreIgnored()
        {
            var pool = new ModifierPool();
            pool.Add(new Modifier(Targets.AC, BonusType.Deflection, 2, "Off") { active = false });
            Assert.That(pool.Get(Targets.AC).Total, Is.EqualTo(0));
        }
    }
}

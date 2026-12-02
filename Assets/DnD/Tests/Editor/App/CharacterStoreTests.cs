using System.IO;
using DnD.App;
using DnD.Core;
using NUnit.Framework;

namespace DnD.Tests
{
    /// <summary>Save/load through Unity's JsonUtility. Runs only inside Unity (Test Runner window).</summary>
    public class CharacterStoreTests
    {
        string root;

        [SetUp]
        public void SetUp()
        {
            root = Path.Combine(Path.GetTempPath(), "dnd-store-tests-" + System.Guid.NewGuid().ToString("N"));
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }

        [Test]
        public void SaveAndLoadKeepsEverything()
        {
            var store = new CharacterStore(root);
            var c = CharacterFactory.Create("Lidda", "halfling", "rogue");
            c.abilityScores = new[] { 10, 17, 12, 14, 10, 8 };
            c.abilityTemp[1] = -2;
            c.maxHp = 17;
            c.currentHp = 11;
            c.skills.Add(new SkillRank("hide", 4));
            c.skills.Add(new SkillRank("craft", 2, "traps"));
            c.feats.Add(new FeatEntry("skill_focus", "hide"));
            c.customModifiers.Add(new Modifier(Targets.AC, BonusType.Deflection, 2, "Shield of faith"));
            c.spells.Add(new SpellEntry { name = "Light", level = 0 });
            c.classes.Add(new ClassLevel(Srd.CustomClassId, 2) { customName = "Shadowdancer", customClassSkills = { "hide" } });
            store.Save(c);

            var loaded = new CharacterStore(root).LoadAll();
            Assert.That(loaded, Has.Count.EqualTo(1));
            var l = loaded[0];
            Assert.That(l.id, Is.EqualTo(c.id));
            Assert.That(l.abilityScores, Is.EqualTo(c.abilityScores));
            Assert.That(l.abilityTemp[1], Is.EqualTo(-2));
            Assert.That((l.maxHp, l.currentHp), Is.EqualTo((17, 11)));
            Assert.That(l.skills, Has.Count.EqualTo(2));
            Assert.That(l.skills[1].subtype, Is.EqualTo("traps"));
            Assert.That(l.feats[0].parameter, Is.EqualTo("hide"));
            Assert.That(l.customModifiers[0].type, Is.EqualTo(BonusType.Deflection));
            Assert.That(l.inventory.Count, Is.EqualTo(c.inventory.Count));
            Assert.That(l.classes[1].customClassSkills, Is.EqualTo(new[] { "hide" }));
            Assert.That(CharacterCalculator.Calculate(l).ac.Total, Is.EqualTo(CharacterCalculator.Calculate(c).ac.Total));
        }

        [Test]
        public void ImportGivesANewIdWhenTheCharacterAlreadyExists()
        {
            var store = new CharacterStore(root);
            var c = CharacterFactory.Create("Tordek", "dwarf", "fighter");
            store.Save(c);
            var existing = store.LoadAll();

            var imported = store.Import(CharacterStore.ToJson(c, pretty: true), existing);
            Assert.That(imported.id, Is.Not.EqualTo(c.id));
            Assert.That(imported.name, Is.EqualTo("Tordek"));
            Assert.That(store.LoadAll(), Has.Count.EqualTo(2));
        }

        [Test]
        public void ImportRejectsGarbage()
        {
            var store = new CharacterStore(root);
            Assert.Throws<System.FormatException>(() => store.Import("hello", new Character[0]));
        }

        [Test]
        public void DeleteMovesToTrash()
        {
            var store = new CharacterStore(root);
            var c = CharacterFactory.Create("Mialee", "elf", "wizard");
            store.Save(c);
            store.Delete(c);
            Assert.That(store.LoadAll(), Is.Empty);
            Assert.That(File.Exists(Path.Combine(store.Folder, "trash", c.id + ".json")), Is.True);
        }

        [Test]
        public void DuplicateGetsNewIds()
        {
            var c = CharacterFactory.Create("Jozan", "human", "cleric");
            var copy = CharacterStore.Duplicate(c);
            Assert.That(copy.id, Is.Not.EqualTo(c.id));
            Assert.That(copy.name, Is.EqualTo("Jozan (copy)"));
            Assert.That(copy.inventory[0].id, Is.Not.EqualTo(c.inventory[0].id));
            Assert.That(copy.inventory[0].name, Is.EqualTo(c.inventory[0].name));
        }
    }
}

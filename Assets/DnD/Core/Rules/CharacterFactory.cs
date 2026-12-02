using System;

namespace DnD.Core
{
    public static class CharacterFactory
    {
        /// <summary>A level-1 character with standard starting gear for the class.</summary>
        public static Character Create(string name, string raceId, string classId)
        {
            var c = new Character
            {
                name = string.IsNullOrWhiteSpace(name) ? "New Character" : name.Trim(),
                raceId = Srd.FindRace(raceId) != null ? raceId : "human",
            };
            c.classes.Add(new ClassLevel(Srd.FindClass(classId) != null ? classId : "fighter", 1));
            c.money.gp = 100;
            AddStartingGear(c);
            return c;
        }

        /// <summary>A copy with a new id, so it can live next to the original.</summary>
        public static Character Duplicate(Character source, Func<Character, string> serialize, Func<string, Character> deserialize)
        {
            var copy = deserialize(serialize(source));
            copy.id = Guid.NewGuid().ToString("N");
            copy.name = source.name + " (copy)";
            copy.createdUtc = DateTime.UtcNow.ToString("o");
            copy.modifiedUtc = copy.createdUtc;
            foreach (var item in copy.inventory) item.id = Guid.NewGuid().ToString("N");
            return copy;
        }

        static void AddStartingGear(Character c)
        {
            var size = Srd.RaceOrDefault(c.raceId).size;
            void Weapon(string n)
            {
                var w = Srd.FindWeapon(n);
                if (w == null) return;
                var item = ItemFactory.FromWeapon(w, size);
                item.equipped = true;
                c.inventory.Add(item);
            }
            void Armor(string n)
            {
                var a = Srd.FindArmor(n);
                if (a == null) return;
                var item = ItemFactory.FromArmor(a, size);
                item.equipped = true;
                c.inventory.Add(item);
            }

            switch (c.classes[0].classId)
            {
                case "barbarian": Weapon("Greataxe"); Armor("Hide"); break;
                case "bard": Weapon("Rapier"); Armor("Leather"); break;
                case "cleric": Weapon("Mace, heavy"); Armor("Scale mail"); Armor("Shield, heavy wooden"); break;
                case "druid": Weapon("Scimitar"); Armor("Hide"); Armor("Shield, light wooden"); break;
                case "fighter": Weapon("Longsword"); Armor("Chainmail"); Armor("Shield, heavy steel"); break;
                case "monk": Weapon("Unarmed strike"); break;
                case "paladin": Weapon("Longsword"); Armor("Scale mail"); Armor("Shield, heavy wooden"); break;
                case "ranger": Weapon("Longsword"); Weapon("Longbow"); Armor("Studded leather"); break;
                case "rogue": Weapon("Sword, short"); Armor("Leather"); break;
                case "sorcerer": Weapon("Spear"); break;
                case "wizard": Weapon("Quarterstaff"); break;
            }
            var backpack = Srd.Gear;
            foreach (var g in backpack)
            {
                if (g.name == "Backpack (empty)" || g.name == "Bedroll" || g.name == "Waterskin" || g.name == "Rations, trail (per day)")
                {
                    var item = ItemFactory.FromGear(g);
                    if (g.name.StartsWith("Rations")) item.quantity = 4;
                    c.inventory.Add(item);
                }
            }
        }
    }
}

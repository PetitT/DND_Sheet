using System;

namespace DnD.Core
{
    /// <summary>Upgrades characters saved by older versions of the app.</summary>
    public static class Migrations
    {
        /// <summary>
        /// Schema 1 calculated ability scores (base + racial + level increases) and max HP (hit dice + Con).
        /// Schema 2 lets the player write them, so the old calculated values become the written ones.
        /// </summary>
        public static void ToVersion2(Character c)
        {
            var race = Srd.RaceOrDefault(c.raceId);
            var scores = new int[6];
            for (int i = 0; i < 6; i++)
            {
                int b = c.abilityBase != null && i < c.abilityBase.Length ? c.abilityBase[i] : 10;
                int inc = c.abilityIncreases != null && i < c.abilityIncreases.Length ? c.abilityIncreases[i] : 0;
                scores[i] = b + race.abilityAdjustments[i] + inc;
            }
            c.abilityScores = scores;
            c.abilityTemp = new int[6];

            c.maxHp = LegacyMaxHp(c, Srd.AbilityModifier(scores[(int)Ability.Con]));
            c.currentHp = c.maxHp - c.damageTaken;
            c.damageTaken = 0;
            c.hitDiceRolledTotal = 0;
            c.schemaVersion = 2;
        }

        static int LegacyMaxHp(Character c, int con)
        {
            int level = c.TotalLevel;
            if (level <= 0) return 0;
            int hp;
            if (c.hitDiceRolledTotal > 0)
            {
                hp = c.hitDiceRolledTotal + Math.Max(con * level, level - c.hitDiceRolledTotal);
            }
            else
            {
                hp = 0;
                bool first = true;
                foreach (var cl in c.classes)
                {
                    var info = ClassInfo.From(cl);
                    for (int i = 0; i < info.levels; i++)
                    {
                        int die = first ? info.hitDie : info.hitDie / 2 + 1;
                        hp += Math.Max(1, die + con);
                        first = false;
                    }
                }
            }
            foreach (var f in c.feats)
                if (f.featId == "toughness") hp += 3;
            return hp;
        }
    }
}

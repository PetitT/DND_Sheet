using System;

namespace DnD.Core
{
    /// <summary>Uniform view over an SRD class or a player-defined custom class.</summary>
    public class ClassInfo
    {
        public string id;
        public string name;
        public int levels;
        public int hitDie;
        public Progression bab;
        public bool fortGood;
        public bool refGood;
        public bool willGood;
        public int skillPoints;
        public ClassDef def;

        public static ClassInfo From(ClassLevel cl)
        {
            var def = Srd.FindClass(cl.classId);
            if (def == null)
            {
                return new ClassInfo
                {
                    id = cl.classId,
                    name = string.IsNullOrWhiteSpace(cl.customName) ? "Custom class" : cl.customName,
                    levels = Math.Max(0, cl.levels),
                    hitDie = Math.Max(1, cl.customHitDie),
                    bab = cl.customBab,
                    fortGood = cl.customFortGood,
                    refGood = cl.customRefGood,
                    willGood = cl.customWillGood,
                    skillPoints = Math.Max(0, cl.customSkillPoints),
                    classSkills = (System.Collections.Generic.IReadOnlyList<string>)cl.customClassSkills ?? Array.Empty<string>(),
                };
            }
            return new ClassInfo
            {
                id = def.id,
                name = def.name,
                levels = Math.Max(0, cl.levels),
                hitDie = def.hitDie,
                bab = def.bab,
                fortGood = def.fortGood,
                refGood = def.refGood,
                willGood = def.willGood,
                skillPoints = def.skillPoints,
                classSkills = def.classSkills,
                def = def,
            };
        }

        public int BaseAttack => BaseAttackFor(bab, levels);

        public static int BaseAttackFor(Progression p, int level) => p switch
        {
            Progression.Good => level,
            Progression.Average => level * 3 / 4,
            _ => level / 2,
        };

        /// <summary>Good save: 2 + level/2. Poor save: level/3.</summary>
        public static int BaseSave(bool good, int level) =>
            level <= 0 ? 0 : good ? 2 + level / 2 : level / 3;

        public System.Collections.Generic.IReadOnlyList<string> classSkills = Array.Empty<string>();

        public bool HasClassSkill(string skillId)
        {
            var skill = Srd.FindSkill(skillId);
            foreach (var s in classSkills)
            {
                if (s == skillId) return true;
                if (s == "knowledge" && skill != null && skill.isKnowledge) return true;
            }
            return false;
        }
    }
}

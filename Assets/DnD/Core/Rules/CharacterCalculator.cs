using System;
using System.Collections.Generic;

namespace DnD.Core
{
    /// <summary>Turns a <see cref="Character"/> into a <see cref="CharacterSheet"/> using D&amp;D 3.5 rules.</summary>
    public static class CharacterCalculator
    {
        static readonly Ability[] AllAbilities = { Ability.Str, Ability.Dex, Ability.Con, Ability.Int, Ability.Wis, Ability.Cha };

        static readonly HashSet<BonusType> NotTouch = new HashSet<BonusType> { BonusType.Armor, BonusType.Shield, BonusType.NaturalArmor };
        static readonly HashSet<BonusType> NotFlatFooted = new HashSet<BonusType> { BonusType.Dodge };

        public static CharacterSheet Calculate(Character c)
        {
            c.EnsureValid();
            var sheet = new CharacterSheet { character = c };
            sheet.race = Srd.RaceOrDefault(c.raceId);
            sheet.size = sheet.race.size;
            foreach (var cl in c.classes)
            {
                if (cl.levels > 0) sheet.classes.Add(ClassInfo.From(cl));
            }
            sheet.level = c.TotalLevel;
            sheet.nextLevelXp = Srd.ExperienceForLevel(Math.Max(1, sheet.level) + 1);

            var pool = BuildPool(c, sheet);

            CalculateAbilities(c, sheet, pool);
            CalculateEncumbrance(c, sheet);
            AddClassFeatures(sheet, pool);
            CalculateHitPoints(c, sheet, pool);
            CalculateDefense(sheet, pool);
            CalculateOffense(sheet, pool);
            CalculateSaves(sheet, pool);
            CalculateSpeed(sheet, pool);
            CalculateSkills(c, sheet, pool);
            CalculateAttacks(c, sheet, pool);
            CalculateSpellcasting(c, sheet);
            CalculateBudgets(c, sheet);
            return sheet;
        }

        // ---------------------------------------------------------------- modifiers

        static ModifierPool BuildPool(Character c, CharacterSheet sheet)
        {
            var pool = new ModifierPool();
            pool.AddRange(sheet.race.modifiers, sheet.race.name);

            foreach (var feat in c.feats)
            {
                var def = Srd.FindFeat(feat.featId);
                string featName = def != null ? def.name : (string.IsNullOrEmpty(feat.customName) ? "Feat" : feat.customName);
                if (def != null)
                {
                    pool.AddRange(def.modifiers, featName);
                    if (def.id == "skill_focus" && !string.IsNullOrEmpty(feat.parameter))
                    {
                        pool.Add(new Modifier(Targets.Skill(feat.parameter), BonusType.Untyped, 3, "Skill Focus"));
                    }
                }
                pool.AddRange(feat.modifiers, featName);
            }

            foreach (var item in c.inventory)
            {
                if (!item.equipped) continue;
                if (item.kind == ItemKind.Armor)
                {
                    pool.Add(new Modifier(Targets.AC, BonusType.Armor, item.armorBonus + item.enhancement, item.name));
                }
                else if (item.kind == ItemKind.Shield)
                {
                    pool.Add(new Modifier(Targets.AC, BonusType.Shield, item.armorBonus + item.enhancement, item.name));
                }
                pool.AddRange(item.modifiers, item.name);
            }

            pool.AddRange(c.customModifiers, "Custom");
            return pool;
        }

        // ---------------------------------------------------------------- abilities

        static void CalculateAbilities(Character c, CharacterSheet sheet, ModifierPool pool)
        {
            foreach (var a in AllAbilities)
            {
                int i = (int)a;
                var stat = new Stat()
                    .Add("Base", c.abilityBase[i], keepZero: true)
                    .Add($"{sheet.race.name} racial", sheet.race.abilityAdjustments[i])
                    .Add("Level increases", c.abilityIncreases[i])
                    .AddAll(pool.Get(Targets.Ability(a)));
                sheet.abilities[i] = stat;
                sheet.abilityMods[i] = Srd.AbilityModifier(Math.Max(0, stat.Total));
            }
        }

        // ---------------------------------------------------------------- weight & armor

        static void CalculateEncumbrance(Character c, CharacterSheet sheet)
        {
            float weight = c.money.CoinCount / 50f;
            int armorPenalty = 0;
            int maxDex = 99;
            int asf = 0;
            foreach (var item in c.inventory)
            {
                if (item.carried) weight += item.TotalWeight;
                if (!item.equipped || (item.kind != ItemKind.Armor && item.kind != ItemKind.Shield)) continue;
                int penalty = item.armorCheckPenalty;
                if (item.masterwork && penalty < 0) penalty += 1;
                armorPenalty += Math.Min(0, penalty);
                maxDex = Math.Min(maxDex, item.maxDex);
                asf += Math.Max(0, item.spellFailure);
            }

            var (light, medium, heavy) = Srd.CarryingCapacity(sheet.Score(Ability.Str), sheet.size);
            sheet.carriedWeight = weight;
            sheet.lightLoad = light;
            sheet.mediumLoad = medium;
            sheet.heavyLoad = heavy;
            sheet.load = weight <= light ? LoadCategory.Light
                : weight <= medium ? LoadCategory.Medium
                : weight <= heavy ? LoadCategory.Heavy
                : LoadCategory.Overloaded;

            // Load and armor limits don't stack: the worse one applies.
            int loadMaxDex = 99, loadPenalty = 0;
            switch (sheet.load)
            {
                case LoadCategory.Medium: loadMaxDex = 3; loadPenalty = -3; break;
                case LoadCategory.Heavy: loadMaxDex = 1; loadPenalty = -6; break;
                case LoadCategory.Overloaded: loadMaxDex = 0; loadPenalty = -6; break;
            }
            sheet.maxDexBonus = Math.Min(maxDex, loadMaxDex);
            sheet.armorCheckPenalty = Math.Min(armorPenalty, loadPenalty);
            sheet.arcaneSpellFailure = asf;

            if (sheet.load == LoadCategory.Overloaded)
                sheet.warnings.Add($"Carrying {weight:0.#} lb, more than the heavy load limit of {heavy:0} lb.");
        }

        static bool WearsArmor(Character c, ArmorCategory atLeast)
        {
            foreach (var item in c.inventory)
            {
                if (item.equipped && item.kind == ItemKind.Armor && item.armorCategory >= atLeast) return true;
            }
            return false;
        }

        static bool CarriesShield(Character c)
        {
            foreach (var item in c.inventory)
                if (item.equipped && item.kind == ItemKind.Shield) return true;
            return false;
        }

        // ---------------------------------------------------------------- class features

        static int ClassLevel(CharacterSheet sheet, string classId)
        {
            int total = 0;
            foreach (var c in sheet.classes) if (c.id == classId) total += c.levels;
            return total;
        }

        static void AddClassFeatures(CharacterSheet sheet, ModifierPool pool)
        {
            var c = sheet.character;
            bool unarmored = !WearsArmor(c, ArmorCategory.Light) && !CarriesShield(c);
            bool lightLoad = sheet.load == LoadCategory.Light;

            int monk = ClassLevel(sheet, "monk");
            if (monk > 0 && unarmored && lightLoad)
            {
                int wis = Math.Max(0, sheet.Mod(Ability.Wis));
                pool.Add(new Modifier(Targets.AC, BonusType.Untyped, wis, "Monk AC bonus (Wis)"));
                pool.Add(new Modifier(Targets.AC, BonusType.Untyped, monk / 5, "Monk AC bonus (level)"));
                pool.Add(new Modifier(Targets.Speed, BonusType.Enhancement, 10 * (monk / 3), "Monk fast movement"));
            }

            int barbarian = ClassLevel(sheet, "barbarian");
            if (barbarian > 0 && !WearsArmor(c, ArmorCategory.Heavy) && sheet.load != LoadCategory.Heavy && sheet.load != LoadCategory.Overloaded)
            {
                pool.Add(new Modifier(Targets.Speed, BonusType.Untyped, 10, "Barbarian fast movement"));
            }

            if (ClassLevel(sheet, "paladin") >= 2)
            {
                pool.Add(new Modifier(Targets.AllSaves, BonusType.Untyped, Math.Max(0, sheet.Mod(Ability.Cha)), "Divine grace (Cha)"));
            }
        }

        // ---------------------------------------------------------------- hit points

        static void CalculateHitPoints(Character c, CharacterSheet sheet, ModifierPool pool)
        {
            var hp = new Stat();
            int con = sheet.Mod(Ability.Con);
            if (sheet.level > 0)
            {
                if (c.hitDiceRolledTotal > 0)
                {
                    hp.Add("Hit dice (rolled)", c.hitDiceRolledTotal);
                    hp.Add("Constitution", Math.Max(con * sheet.level, sheet.level - c.hitDiceRolledTotal));
                }
                else
                {
                    bool first = true;
                    foreach (var cls in sheet.classes)
                    {
                        for (int i = 0; i < cls.levels; i++)
                        {
                            int die = first ? cls.hitDie : cls.hitDie / 2 + 1;
                            // A level never gives less than 1 hit point, even with a Con penalty.
                            int conPart = Math.Max(con, 1 - die);
                            hp.Add(first ? $"{cls.name} 1st level (max d{cls.hitDie})" : $"{cls.name} (avg d{cls.hitDie})", die);
                            hp.Add("Constitution", conPart);
                            first = false;
                        }
                    }
                    Merge(hp);
                }
            }
            hp.AddAll(pool.Get(Targets.HP));
            sheet.maxHp = hp;
        }

        /// <summary>Combines parts that share a label (e.g. one "Constitution" line instead of one per level).</summary>
        static void Merge(Stat stat)
        {
            var order = new List<string>();
            var sums = new Dictionary<string, int>();
            foreach (var p in stat.parts)
            {
                if (!sums.ContainsKey(p.label))
                {
                    order.Add(p.label);
                    sums[p.label] = 0;
                }
                sums[p.label] += p.value;
            }
            stat.parts.Clear();
            foreach (var label in order) stat.Add(label, sums[label]);
        }

        // ---------------------------------------------------------------- AC & initiative

        static void CalculateDefense(CharacterSheet sheet, ModifierPool pool)
        {
            int dex = sheet.Mod(Ability.Dex);
            int dexToAc = Math.Min(dex, sheet.maxDexBonus);
            string dexLabel = dexToAc < dex ? $"Dexterity (capped at {sheet.maxDexBonus})" : "Dexterity";
            int size = Srd.SizeModifier(sheet.size);

            sheet.ac = new Stat().Add("Base", 10, true).Add(dexLabel, dexToAc).Add("Size", size)
                .AddAll(pool.Get(new[] { Targets.AC }, null));
            sheet.touchAc = new Stat().Add("Base", 10, true).Add(dexLabel, dexToAc).Add("Size", size)
                .AddAll(pool.Get(new[] { Targets.AC }, NotTouch));
            sheet.flatFootedAc = new Stat().Add("Base", 10, true).Add(dexLabel, Math.Min(0, dexToAc)).Add("Size", size)
                .AddAll(pool.Get(new[] { Targets.AC }, NotFlatFooted));

            sheet.initiative = new Stat().Add("Dexterity", dex).AddAll(pool.Get(Targets.Initiative));
        }

        // ---------------------------------------------------------------- attacks

        static void CalculateOffense(CharacterSheet sheet, ModifierPool pool)
        {
            var bab = new Stat();
            foreach (var cls in sheet.classes) bab.Add($"{cls.name} {cls.levels}", cls.BaseAttack);
            sheet.baseAttack = bab;

            int total = bab.Total;
            var attacks = new List<int> { total };
            for (int b = total - 5; b > 0 && attacks.Count < 4; b -= 5) attacks.Add(b);
            sheet.iterativeAttacks = attacks.ToArray();

            int size = Srd.SizeModifier(sheet.size);
            sheet.meleeAttack = new Stat().Add("Base attack", total).Add("Strength", sheet.Mod(Ability.Str)).Add("Size", size)
                .AddAll(pool.Get(Targets.Attack, Targets.MeleeAttack));
            sheet.rangedAttack = new Stat().Add("Base attack", total).Add("Dexterity", sheet.Mod(Ability.Dex)).Add("Size", size)
                .AddAll(pool.Get(Targets.Attack, Targets.RangedAttack));
            sheet.grapple = new Stat().Add("Base attack", total).Add("Strength", sheet.Mod(Ability.Str))
                .Add("Size", Srd.GrappleSizeModifier(sheet.size)).AddAll(pool.Get(Targets.Grapple));
        }

        // ---------------------------------------------------------------- saves

        static void CalculateSaves(CharacterSheet sheet, ModifierPool pool)
        {
            sheet.fortitude = Save(sheet, pool, c => c.fortGood, Ability.Con, Targets.Fort);
            sheet.reflex = Save(sheet, pool, c => c.refGood, Ability.Dex, Targets.Ref);
            sheet.will = Save(sheet, pool, c => c.willGood, Ability.Wis, Targets.Will);
        }

        static Stat Save(CharacterSheet sheet, ModifierPool pool, Func<ClassInfo, bool> good, Ability ability, string target)
        {
            var stat = new Stat();
            foreach (var cls in sheet.classes) stat.Add($"{cls.name} {cls.levels}", ClassInfo.BaseSave(good(cls), cls.levels));
            stat.Add(AbilityName(ability), sheet.Mod(ability));
            stat.AddAll(pool.Get(target, Targets.AllSaves));
            return stat;
        }

        // ---------------------------------------------------------------- speed

        static void CalculateSpeed(CharacterSheet sheet, ModifierPool pool)
        {
            int baseSpeed = sheet.race.speed;
            var stat = new Stat().Add($"{sheet.race.name} base speed", baseSpeed, true);
            bool slowed = WearsArmor(sheet.character, ArmorCategory.Medium) || sheet.load >= LoadCategory.Medium;
            if (slowed && !sheet.race.ignoresEncumbranceSpeed)
            {
                stat.Add("Armor or load", Srd.ReducedSpeed(baseSpeed) - baseSpeed);
            }
            if (sheet.load == LoadCategory.Overloaded)
            {
                stat.parts.Clear();
                stat.Add("Overloaded: can only stagger 5 ft", 5, true);
            }
            else
            {
                stat.AddAll(pool.Get(Targets.Speed));
            }
            sheet.speed = stat;
        }

        // ---------------------------------------------------------------- skills

        static bool IsClassSkill(CharacterSheet sheet, string skillId)
        {
            foreach (var cls in sheet.classes) if (cls.HasClassSkill(skillId)) return true;
            return false;
        }

        static void CalculateSkills(Character c, CharacterSheet sheet, ModifierPool pool)
        {
            sheet.maxClassSkillRanks = sheet.level + 3;
            sheet.maxCrossClassRanks = (sheet.level + 3) / 2f;

            foreach (var def in Srd.Skills)
            {
                if (def.hasSubtype)
                {
                    bool any = false;
                    foreach (var entry in c.skills)
                    {
                        if (entry.skillId != def.id) continue;
                        sheet.skills.Add(BuildSkill(c, sheet, pool, def, entry));
                        any = true;
                    }
                    if (!any) sheet.skills.Add(BuildSkill(c, sheet, pool, def, null));
                }
                else
                {
                    sheet.skills.Add(BuildSkill(c, sheet, pool, def, FindRank(c, def.id)));
                }
            }

            float spent = 0;
            foreach (var s in sheet.skills)
            {
                if (s.entry == null) continue;
                spent += s.classSkill ? s.ranks : s.ranks * 2;
                if (s.ranks > s.maxRanks)
                    sheet.warnings.Add($"{s.DisplayName}: {s.ranks:0.#} ranks is above the maximum of {s.maxRanks:0.#}.");
            }
            sheet.skillPointsSpent = spent;
        }

        static SkillRank FindRank(Character c, string skillId)
        {
            foreach (var r in c.skills) if (r.skillId == skillId) return r;
            return null;
        }

        static SkillResult BuildSkill(Character c, CharacterSheet sheet, ModifierPool pool, SkillDef def, SkillRank entry)
        {
            var r = new SkillResult
            {
                def = def,
                entry = entry,
                subtype = entry?.subtype ?? "",
                ranks = entry?.ranks ?? 0,
                classSkill = IsClassSkill(sheet, def.id),
            };
            r.maxRanks = r.classSkill ? sheet.maxClassSkillRanks : sheet.maxCrossClassRanks;
            r.usable = !def.trainedOnly || r.ranks >= 1;

            var stat = new Stat().Add("Ranks", (int)Math.Floor(r.ranks));
            if (def.ability != Ability.None) stat.Add(AbilityName(def.ability), sheet.Mod(def.ability));
            if (def.armorCheck > 0) stat.Add("Armor check penalty", sheet.armorCheckPenalty * def.armorCheck);
            if (def.id == "hide") stat.Add("Size", Srd.HideSizeModifier(sheet.size));
            foreach (var syn in Srd.Synergies)
            {
                if (syn.toSkill != def.id) continue;
                var from = FindRank(c, syn.fromSkill);
                if (from != null && from.ranks >= 5) stat.Add($"Synergy ({Srd.FindSkill(syn.fromSkill).name})", 2);
            }
            stat.AddAll(pool.Get(Targets.Skill(def.id), Targets.AllSkills));
            r.stat = stat;
            return r;
        }

        // ---------------------------------------------------------------- weapons

        static bool HasFeat(Character c, string featId, string parameter = null)
        {
            foreach (var f in c.feats)
            {
                if (f.featId != featId) continue;
                if (parameter == null) return true;
                if (string.Equals(f.parameter?.Trim(), parameter.Trim(), StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        static bool HasWeaponFeat(Character c, string featId, InventoryItem item) =>
            (!string.IsNullOrEmpty(item.baseWeapon) && HasFeat(c, featId, item.baseWeapon)) || HasFeat(c, featId, item.name);

        static void CalculateAttacks(Character c, CharacterSheet sheet, ModifierPool pool)
        {
            var weapons = new List<InventoryItem>();
            foreach (var item in c.inventory)
                if (item.equipped && item.kind == ItemKind.Weapon) weapons.Add(item);
            if (weapons.Count == 0) weapons.Add(ItemFactory.FromWeapon(Srd.FindWeapon("Unarmed strike"), sheet.size));

            foreach (var item in weapons)
            {
                sheet.attacks.Add(BuildAttack(c, sheet, pool, item, item.weaponUse == WeaponUse.Ranged));
                bool thrownMelee = item.weaponUse != WeaponUse.Ranged && item.rangeFt > 0;
                if (thrownMelee) sheet.attacks.Add(BuildAttack(c, sheet, pool, item, true));
            }
        }

        static AttackLine BuildAttack(Character c, CharacterSheet sheet, ModifierPool pool, InventoryItem item, bool ranged)
        {
            int str = sheet.Mod(Ability.Str);
            int dex = sheet.Mod(Ability.Dex);
            bool finesse = !ranged && item.finesse && HasFeat(c, "weapon_finesse") && dex > str;

            var attack = new Stat().Add("Base attack", sheet.baseAttack.Total);
            if (ranged) attack.Add("Dexterity", dex);
            else if (finesse) attack.Add("Dexterity (Weapon Finesse)", dex);
            else attack.Add("Strength", str);
            attack.Add("Size", Srd.SizeModifier(sheet.size));
            if (item.enhancement > 0) attack.Add("Enhancement", item.enhancement);
            else if (item.masterwork) attack.Add("Masterwork", 1);
            if (HasWeaponFeat(c, "weapon_focus", item)) attack.Add("Weapon Focus", 1);
            if (HasWeaponFeat(c, "greater_weapon_focus", item)) attack.Add("Greater Weapon Focus", 1);
            attack.AddAll(pool.Get(Targets.Attack, ranged ? Targets.RangedAttack : Targets.MeleeAttack));

            var damage = new Stat();
            int strDamage = StrengthToDamage(item, ranged, str);
            if (strDamage != 0) damage.Add(item.weaponUse == WeaponUse.TwoHanded && !ranged && str > 0 ? "Strength x1.5" : "Strength", strDamage);
            if (item.enhancement > 0) damage.Add("Enhancement", item.enhancement);
            if (HasWeaponFeat(c, "weapon_specialization", item)) damage.Add("Weapon Specialization", 2);
            if (HasWeaponFeat(c, "greater_weapon_specialization", item)) damage.Add("Greater Weapon Specialization", 2);
            damage.AddAll(pool.Get(Targets.Damage));

            string dice = string.IsNullOrEmpty(item.damage) ? "-" : item.damage;
            int bonus = damage.Total;
            return new AttackLine
            {
                item = item,
                name = ranged && item.weaponUse != WeaponUse.Ranged ? item.name + " (thrown)" : item.name,
                ranged = ranged,
                attack = attack,
                attackText = sheet.IterativeText(attack.Total),
                damageBonus = damage,
                damageText = bonus == 0 || dice == "-" ? dice : dice + Srd.FormatBonus(bonus),
                critical = HasWeaponFeat(c, "improved_critical", item) ? ImprovedCritical(item.critical) : item.critical,
                range = item.rangeFt,
                damageType = item.damageType,
            };
        }

        static int StrengthToDamage(InventoryItem item, bool ranged, int str)
        {
            if (!ranged)
            {
                if (item.weaponUse == WeaponUse.TwoHanded && str > 0) return str * 3 / 2;
                return str;
            }
            string n = (item.baseWeapon + " " + item.name).ToLowerInvariant();
            bool thrown = item.weaponUse != WeaponUse.Ranged || (item.damageType ?? "").ToLowerInvariant().Contains("thrown");
            if (thrown || n.Contains("sling")) return str;
            // Bows apply a Strength penalty but no bonus (composite strength ratings aren't tracked); crossbows ignore Strength.
            if (n.Contains("bow") && !n.Contains("crossbow")) return Math.Min(0, str);
            return 0;
        }

        /// <summary>Doubles a threat range: "x3" → "19-20/x3", "19-20/x2" → "17-20/x2", "18-20/x2" → "15-20/x2".</summary>
        public static string ImprovedCritical(string critical)
        {
            if (string.IsNullOrEmpty(critical) || critical == "-") return critical;
            int slash = critical.IndexOf('/');
            string range = slash >= 0 ? critical.Substring(0, slash) : "20";
            string mult = slash >= 0 ? critical.Substring(slash + 1) : critical;
            int low = 20;
            int dash = range.IndexOf('-');
            if (dash > 0 && int.TryParse(range.Substring(0, dash), out var parsed)) low = parsed;
            int size = 21 - low;
            int newLow = 21 - size * 2;
            return $"{newLow}-20/{mult}";
        }

        // ---------------------------------------------------------------- spells

        static void CalculateSpellcasting(Character c, CharacterSheet sheet)
        {
            foreach (var cls in sheet.classes)
            {
                var sc = cls.def?.spellcasting;
                if (sc == null || cls.levels <= 0) continue;
                int row = Math.Min(cls.levels, 20) - 1;
                var perDay = sc.perDay[row];
                int score = sheet.Score(sc.ability);
                int mod = sheet.Mod(sc.ability);
                var info = new CasterInfo
                {
                    classId = cls.id,
                    className = cls.name,
                    ability = sc.ability,
                    casterLevel = sc.halfCasterLevel ? (cls.levels >= 4 ? cls.levels / 2 : 0) : cls.levels,
                    spontaneous = sc.spontaneous,
                };
                for (int lvl = 0; lvl < perDay.Length; lvl++)
                {
                    if (perDay[lvl] < 0) continue;
                    var sl = new SpellLevelInfo
                    {
                        level = lvl,
                        baseSlots = perDay[lvl],
                        bonusSlots = lvl >= 1 && mod >= lvl ? 1 + (mod - lvl) / 4 : 0,
                        domainSlots = sc.domainSlot && lvl >= 1 ? 1 : 0,
                        abilityTooLow = score < 10 + lvl,
                        saveDc = 10 + lvl + mod,
                        used = UsedSlots(c, cls.id, lvl),
                    };
                    info.levels.Add(sl);
                }
                if (info.levels.Count > 0) sheet.casters.Add(info);
            }
        }

        static int UsedSlots(Character c, string classId, int level)
        {
            foreach (var u in c.spellSlotsUsed)
                if (u.classId == classId && u.level == level) return u.used;
            return 0;
        }

        // ---------------------------------------------------------------- skill points, feats, ability increases

        static void CalculateBudgets(Character c, CharacterSheet sheet)
        {
            int intMod = sheet.Mod(Ability.Int);
            int human = sheet.race.bonusSkillPoints ? 1 : 0;
            int points = 0;
            bool first = true;
            foreach (var cls in sheet.classes)
            {
                for (int i = 0; i < cls.levels; i++)
                {
                    int perLevel = Math.Max(1, cls.skillPoints + intMod) + human;
                    points += first ? perLevel * 4 : perLevel;
                    first = false;
                }
            }
            sheet.skillPointsTotal = points;
            if (sheet.skillPointsSpent > points)
                sheet.warnings.Add($"{sheet.skillPointsSpent:0.#} skill points spent, only {points} available.");

            int feats = sheet.level > 0 ? 1 + sheet.level / 3 : 0;
            if (sheet.race.bonusFeat && sheet.level > 0) feats++;
            int fighter = ClassLevel(sheet, "fighter");
            if (fighter > 0) feats += 1 + fighter / 2;
            int wizard = ClassLevel(sheet, "wizard");
            if (wizard > 0) feats += 1 + wizard / 5; // Scribe Scroll + bonus feats
            int monk = ClassLevel(sheet, "monk");
            if (monk > 0) feats += 1 + (monk >= 2 ? 1 : 0) + (monk >= 6 ? 1 : 0);
            int ranger = ClassLevel(sheet, "ranger");
            if (ranger > 0) feats += 1 + (ranger >= 2 ? 1 : 0) + (ranger >= 3 ? 1 : 0) + (ranger >= 6 ? 1 : 0) + (ranger >= 11 ? 1 : 0);
            sheet.featsAvailable = feats;
            sheet.featsTaken = c.feats.Count;
            if (sheet.featsTaken > feats)
                sheet.warnings.Add($"{sheet.featsTaken} feats taken, {feats} available at this level.");

            sheet.abilityIncreasesAvailable = sheet.level / 4;
            int used = 0;
            foreach (var v in c.abilityIncreases) used += v;
            sheet.abilityIncreasesUsed = used;
            if (used > sheet.abilityIncreasesAvailable)
                sheet.warnings.Add($"{used} ability increases used, {sheet.abilityIncreasesAvailable} available (one per 4 levels).");

            if (sheet.level > 0 && c.experience < Srd.ExperienceForLevel(sheet.level))
                sheet.warnings.Add($"Level {sheet.level} needs {Srd.ExperienceForLevel(sheet.level):N0} XP.");
        }

        public static string AbilityName(Ability a) => a switch
        {
            Ability.Str => "Strength",
            Ability.Dex => "Dexterity",
            Ability.Con => "Constitution",
            Ability.Int => "Intelligence",
            Ability.Wis => "Wisdom",
            Ability.Cha => "Charisma",
            _ => "",
        };
    }
}

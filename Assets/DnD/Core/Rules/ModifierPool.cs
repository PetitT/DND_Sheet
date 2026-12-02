using System;
using System.Collections.Generic;

namespace DnD.Core
{
    /// <summary>
    /// All active bonuses on a character, with 3.5 stacking: bonuses of the same type don't stack
    /// (only the highest counts) except dodge, circumstance, synergy and untyped. Penalties always stack.
    /// </summary>
    public class ModifierPool
    {
        readonly List<Modifier> modifiers = new List<Modifier>();

        public IReadOnlyList<Modifier> All => modifiers;

        public void Add(Modifier m)
        {
            if (m != null && m.active && m.value != 0) modifiers.Add(m);
        }

        public void AddRange(IEnumerable<Modifier> mods, string defaultSource = null)
        {
            if (mods == null) return;
            foreach (var m in mods)
            {
                if (m == null) continue;
                if (string.IsNullOrEmpty(m.source) && defaultSource != null)
                {
                    Add(new Modifier(m.target, m.type, m.value, defaultSource) { active = m.active });
                }
                else
                {
                    Add(m);
                }
            }
        }

        public static bool Stacks(BonusType t) =>
            t == BonusType.Untyped || t == BonusType.Dodge || t == BonusType.Circumstance || t == BonusType.Synergy;

        public Stat Get(params string[] targets) => Get(targets, null);

        /// <summary>Applicable bonuses for any of <paramref name="targets"/>, skipping <paramref name="excludedTypes"/>.</summary>
        public Stat Get(string[] targets, ICollection<BonusType> excludedTypes)
        {
            var stat = new Stat();
            var best = new Dictionary<BonusType, Modifier>();
            foreach (var m in modifiers)
            {
                if (Array.IndexOf(targets, m.target) < 0) continue;
                if (excludedTypes != null && excludedTypes.Contains(m.type)) continue;
                if (m.value < 0 || Stacks(m.type))
                {
                    stat.Add(Label(m), m.value);
                }
                else if (!best.TryGetValue(m.type, out var current) || m.value > current.value)
                {
                    best[m.type] = m;
                }
            }
            foreach (var m in best.Values) stat.Add(Label(m), m.value);
            return stat;
        }

        static string Label(Modifier m)
        {
            string source = string.IsNullOrEmpty(m.source) ? "Misc" : m.source;
            return m.type == BonusType.Untyped ? source : $"{source} ({TypeName(m.type)})";
        }

        public static string TypeName(BonusType t) =>
            t == BonusType.NaturalArmor ? "natural armor" : t.ToString().ToLowerInvariant();
    }
}

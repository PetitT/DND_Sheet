using System.Collections.Generic;
using System.Text;

namespace DnD.Core
{
    /// <summary>One piece of a computed value, e.g. "Dexterity +2".</summary>
    public struct StatPart
    {
        public string label;
        public int value;

        public StatPart(string label, int value)
        {
            this.label = label;
            this.value = value;
        }
    }

    /// <summary>A computed number together with how it was built, so the UI can explain it.</summary>
    public class Stat
    {
        public readonly List<StatPart> parts = new List<StatPart>();

        public int Total
        {
            get
            {
                int t = 0;
                foreach (var p in parts) t += p.value;
                return t;
            }
        }

        public Stat Add(string label, int value, bool keepZero = false)
        {
            if (value != 0 || keepZero) parts.Add(new StatPart(label, value));
            return this;
        }

        public Stat AddAll(Stat other)
        {
            if (other != null) parts.AddRange(other.parts);
            return this;
        }

        public string Explain()
        {
            var sb = new StringBuilder();
            foreach (var p in parts)
            {
                if (sb.Length > 0) sb.Append('\n');
                sb.Append(Srd.FormatBonus(p.value)).Append("  ").Append(p.label);
            }
            if (sb.Length == 0) sb.Append("0");
            return sb.ToString();
        }

        public override string ToString() => Total.ToString();
    }
}

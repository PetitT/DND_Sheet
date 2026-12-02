namespace DnD.Core
{
    // Explicit values: these are stored as integers in save files, so never renumber them.

    public enum Ability
    {
        Str = 0,
        Dex = 1,
        Con = 2,
        Int = 3,
        Wis = 4,
        Cha = 5,
        None = 99,
    }

    public enum Size
    {
        Fine = 0,
        Diminutive = 1,
        Tiny = 2,
        Small = 3,
        Medium = 4,
        Large = 5,
        Huge = 6,
        Gargantuan = 7,
        Colossal = 8,
    }

    /// <summary>D&amp;D 3.5 bonus types. Same-type bonuses don't stack (highest wins) except Dodge, Untyped and Circumstance.</summary>
    public enum BonusType
    {
        Untyped = 0,
        Alchemical = 1,
        Armor = 2,
        Circumstance = 3,
        Competence = 4,
        Deflection = 5,
        Dodge = 6,
        Enhancement = 7,
        Insight = 8,
        Luck = 9,
        Morale = 10,
        NaturalArmor = 11,
        Profane = 12,
        Racial = 13,
        Resistance = 14,
        Sacred = 15,
        Shield = 16,
        Size = 17,
        Synergy = 18,
    }

    public enum Progression
    {
        Poor = 0,
        Average = 1,
        Good = 2,
    }

    public enum ItemKind
    {
        Gear = 0,
        Weapon = 1,
        Armor = 2,
        Shield = 3,
        Magic = 4,
        Consumable = 5,
    }

    public enum ArmorCategory
    {
        None = 0,
        Light = 1,
        Medium = 2,
        Heavy = 3,
        Shield = 4,
    }

    public enum WeaponUse
    {
        Light = 0,
        OneHanded = 1,
        TwoHanded = 2,
        Ranged = 3,
        Unarmed = 4,
    }

    public enum WeaponCategory
    {
        Simple = 0,
        Martial = 1,
        Exotic = 2,
    }

    public enum LoadCategory
    {
        Light = 0,
        Medium = 1,
        Heavy = 2,
        Overloaded = 3,
    }
}

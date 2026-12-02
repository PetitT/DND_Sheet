namespace DnD.Core
{
    /// <summary>Creates inventory items from SRD entries. Items copy their stats, so the player can edit them freely.</summary>
    public static class ItemFactory
    {
        static bool IsSmall(Size size) => size <= Size.Small;

        public static InventoryItem FromWeapon(WeaponDef w, Size wielderSize)
        {
            bool small = IsSmall(wielderSize);
            return new InventoryItem
            {
                name = w.name,
                baseWeapon = w.name,
                kind = ItemKind.Weapon,
                weaponUse = w.use,
                weaponCategory = w.category,
                damage = small ? w.damageSmall : w.damageMedium,
                critical = w.critical,
                rangeFt = w.range,
                damageType = w.damageType,
                weight = small ? w.weight / 2f : w.weight,
                costGp = w.cost,
                finesse = Srd.IsFinesseWeapon(w),
            };
        }

        public static InventoryItem FromArmor(ArmorDef a, Size wearerSize)
        {
            bool small = IsSmall(wearerSize);
            return new InventoryItem
            {
                name = a.name,
                kind = a.category == ArmorCategory.Shield ? ItemKind.Shield : ItemKind.Armor,
                armorCategory = a.category,
                armorBonus = a.bonus,
                maxDex = a.maxDex,
                armorCheckPenalty = a.checkPenalty,
                spellFailure = a.spellFailure,
                weight = small ? a.weight / 2f : a.weight,
                costGp = a.cost,
            };
        }

        public static InventoryItem FromGear(GearDef g) => new InventoryItem
        {
            name = g.name,
            kind = g.kind,
            weight = g.weight,
            costGp = g.cost,
        };
    }
}

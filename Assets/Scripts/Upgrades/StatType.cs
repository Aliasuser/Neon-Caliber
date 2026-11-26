namespace NeonCaliber.Upgrades
{
    /// <summary>
    /// Player stats that upgrades can modify. Percent stats use 0.2 = +20%; flat stats add whole units.
    /// Append new values at the end only (assets store the number).
    /// </summary>
    public enum StatType
    {
        Damage,          // percent
        FireRate,        // percent
        MoveSpeed,       // percent
        MagazineSize,    // flat (rounds)
        ReloadSpeed,     // percent (faster)
        MaxHealth,       // flat (hearts)
        PickupRadius,    // percent
        ProjectileSpeed, // percent
        ProjectileCount, // flat (extra bullets per shot)
        None             // upgrade has no stat (perk only)
    }
}

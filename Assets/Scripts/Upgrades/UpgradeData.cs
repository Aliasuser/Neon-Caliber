using UnityEngine;

namespace NeonCaliber.Upgrades
{
    /// <summary>One draftable upgrade card: a stat bonus, a perk, or both.</summary>
    [CreateAssetMenu(menuName = "Neon Caliber/Upgrade Data", fileName = "UpgradeData")]
    public class UpgradeData : ScriptableObject
    {
        public string Title = "UPGRADE";
        [TextArea] public string Description = "+10%";

        [Header("Stat")]
        public StatType Stat;
        [Tooltip("Percent stats: 0.2 = +20%. Flat stats (MagazineSize, MaxHealth, ProjectileCount): whole units.")]
        public float Amount = 0.1f;
        [Min(1)] public int MaxStacks = 5;

        [Tooltip("Rarer cards show up less often in the draft.")]
        public UpgradeRarity Rarity = UpgradeRarity.Common;

        [Header("Skill Tree")]
        public UpgradeTree Tree = UpgradeTree.None;
        [Range(0, 3)] public int Tier;
        [Tooltip("Only offered once this upgrade is owned.")]
        public UpgradeData Prerequisite;

        [Header("Perk")]
        [Tooltip("Optional. Spawned once when first picked; its scripts hook into CombatEvents.")]
        public GameObject PerkPrefab;
    }
}

using UnityEngine;

namespace NeonCaliber.Upgrades
{
    /// <summary>One draftable upgrade card. (Tree/tier/prerequisites come later in M2.)</summary>
    [CreateAssetMenu(menuName = "Neon Caliber/Upgrade Data", fileName = "UpgradeData")]
    public class UpgradeData : ScriptableObject
    {
        public string Title = "UPGRADE";
        [TextArea] public string Description = "+10%";
        public StatType Stat;
        [Tooltip("Percent stats: 0.2 = +20%. Flat stats (MagazineSize, MaxHealth): whole units.")]
        public float Amount = 0.1f;
        [Min(1)] public int MaxStacks = 5;
    }
}

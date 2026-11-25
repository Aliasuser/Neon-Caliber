using UnityEngine;

namespace NeonCaliber.Player
{
    /// <summary>XP needed per level: Base + Growth * (level - 1).</summary>
    [CreateAssetMenu(menuName = "Neon Caliber/Level Curve Data", fileName = "LevelCurveData")]
    public class LevelCurveData : ScriptableObject
    {
        [Tooltip("XP needed to go from level 1 to 2.")]
        [Min(1)] public int BaseXp = 5;
        [Tooltip("Extra XP needed for each level after that.")]
        [Min(0)] public int GrowthPerLevel = 3;

        public int XpToNextLevel(int level) => BaseXp + GrowthPerLevel * Mathf.Max(0, level - 1);
    }
}

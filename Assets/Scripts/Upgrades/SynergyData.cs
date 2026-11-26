using UnityEngine;

namespace NeonCaliber.Upgrades
{
    /// <summary>A cross-tree bonus: owning both required upgrades unlocks a free perk.</summary>
    [CreateAssetMenu(menuName = "Neon Caliber/Synergy Data", fileName = "SynergyData")]
    public class SynergyData : ScriptableObject
    {
        public string Title = "SYNERGY";
        [TextArea] public string Description = "";

        [Header("Requirements (pick from different trees)")]
        public UpgradeData RequiredA;
        public UpgradeData RequiredB;

        [Header("Reward")]
        [Tooltip("Spawned once when the synergy activates; its scripts hook into CombatEvents.")]
        public GameObject PerkPrefab;
    }
}

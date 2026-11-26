using System;
using UnityEngine;

namespace NeonCaliber.Upgrades
{
    /// <summary>Draft weight and display colour for each rarity. Index = (int)UpgradeRarity.</summary>
    [CreateAssetMenu(menuName = "Neon Caliber/Upgrade Rarity Table", fileName = "UpgradeRarityTable")]
    public class UpgradeRarityTable : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            public string Label = "COMMON";
            [Tooltip("Relative chance per card slot. Higher = more common.")]
            [Min(0f)] public float Weight = 1f;
            public Color Color = Color.white;
        }

        [SerializeField] private Entry[] _entries = new Entry[0];

        public float WeightOf(UpgradeRarity rarity) => TryGet(rarity, out var e) ? e.Weight : 1f;
        public Color ColorOf(UpgradeRarity rarity) => TryGet(rarity, out var e) ? e.Color : Color.white;
        public string LabelOf(UpgradeRarity rarity) => TryGet(rarity, out var e) ? e.Label : rarity.ToString().ToUpperInvariant();

        private bool TryGet(UpgradeRarity rarity, out Entry entry)
        {
            int i = (int)rarity;
            entry = i >= 0 && i < _entries.Length ? _entries[i] : null;
            return entry != null;
        }
    }
}

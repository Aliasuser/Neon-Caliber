using System;
using System.Collections.Generic;
using UnityEngine;

namespace NeonCaliber.Upgrades
{
    /// <summary>After every upgrade pick, activates any synergy whose two required upgrades are now owned.</summary>
    public class SynergyEvaluator : MonoBehaviour
    {
        [SerializeField] private UpgradeManager _upgrades;
        [SerializeField] private List<SynergyData> _synergies = new List<SynergyData>();

        private readonly HashSet<SynergyData> _active = new HashSet<SynergyData>();
        private readonly List<SynergyData> _activeList = new List<SynergyData>();

        /// <summary>(synergy) once, when it activates — show a toast.</summary>
        public event Action<SynergyData> SynergyActivated;

        public bool IsActive(SynergyData synergy) => _active.Contains(synergy);
        /// <summary>Active synergies in activation order.</summary>
        public IReadOnlyList<SynergyData> Active => _activeList;

        private void OnEnable() => _upgrades.UpgradeChosen += OnUpgradeChosen;
        private void OnDisable() => _upgrades.UpgradeChosen -= OnUpgradeChosen;

        private void OnUpgradeChosen(UpgradeData _)
        {
            foreach (var s in _synergies)
            {
                if (s == null || _active.Contains(s) || !Owns(s.RequiredA) || !Owns(s.RequiredB)) continue;

                _active.Add(s);
                _activeList.Add(s);
                if (s.PerkPrefab != null) Instantiate(s.PerkPrefab, transform);
                SynergyActivated?.Invoke(s);
            }
        }

        private bool Owns(UpgradeData upgrade) => upgrade != null && _upgrades.StacksOf(upgrade) > 0;
    }
}

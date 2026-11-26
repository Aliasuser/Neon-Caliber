using System;
using System.Collections.Generic;
using NeonCaliber.Player;
using UnityEngine;

namespace NeonCaliber.Upgrades
{
    /// <summary>
    /// On level-up: pauses the game and offers random upgrades; applies the chosen one to PlayerStats.
    /// Queues multiple level-ups. UI listens to DraftOpened/DraftClosed and calls Choose().
    /// </summary>
    public class UpgradeManager : MonoBehaviour
    {
        [SerializeField] private PlayerExperience _experience;
        [SerializeField] private PlayerStats _stats;
        [Tooltip("Disabled while the draft is open so clicks don't fire the weapon.")]
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private List<UpgradeData> _upgradePool = new List<UpgradeData>();
        [SerializeField, Min(1)] private int _choicesPerDraft = 3;
        [Tooltip("Optional. Rarity weights for offers; without it every card is equally likely.")]
        [SerializeField] private UpgradeRarityTable _rarities;

        private readonly Dictionary<UpgradeData, int> _stacks = new Dictionary<UpgradeData, int>();
        private readonly List<UpgradeData> _offers = new List<UpgradeData>();
        private readonly List<UpgradeData> _candidates = new List<UpgradeData>();
        private readonly List<UpgradeData> _owned = new List<UpgradeData>();
        private int _pendingDrafts;

        /// <summary>(offered upgrades) — show the cards.</summary>
        public event Action<IReadOnlyList<UpgradeData>> DraftOpened;
        public event Action DraftClosed;
        /// <summary>(upgrade) every time a card is picked.</summary>
        public event Action<UpgradeData> UpgradeChosen;

        public bool IsDraftOpen { get; private set; }
        /// <summary>Every upgrade picked at least once, in pick order.</summary>
        public IReadOnlyList<UpgradeData> Owned => _owned;
        public UpgradeRarityTable Rarities => _rarities;

        public int StacksOf(UpgradeData upgrade) => _stacks.TryGetValue(upgrade, out int n) ? n : 0;

        private void OnEnable() => _experience.LeveledUp += OnLeveledUp;
        private void OnDisable() => _experience.LeveledUp -= OnLeveledUp;

        private void OnLeveledUp(int level)
        {
            _pendingDrafts++;
            if (!IsDraftOpen) OpenDraft();
        }

        private void OpenDraft()
        {
            BuildOffers();
            if (_offers.Count == 0)
            {
                _pendingDrafts = 0; // everything maxed out
                return;
            }

            IsDraftOpen = true;
            Time.timeScale = 0f;
            _input.enabled = false;
            DraftOpened?.Invoke(_offers);
        }

        /// <summary>Called by the UI with one of the offered upgrades.</summary>
        public void Choose(UpgradeData upgrade)
        {
            if (!IsDraftOpen || !_offers.Contains(upgrade)) return;

            _stacks[upgrade] = StacksOf(upgrade) + 1;
            if (StacksOf(upgrade) == 1) _owned.Add(upgrade);
            if (upgrade.Stat != StatType.None) _stats.Add(upgrade.Stat, upgrade.Amount);
            if (upgrade.PerkPrefab != null && StacksOf(upgrade) == 1) Instantiate(upgrade.PerkPrefab, transform);
            UpgradeChosen?.Invoke(upgrade);
            _pendingDrafts--;

            if (_pendingDrafts > 0)
            {
                BuildOffers();
                if (_offers.Count > 0) { DraftOpened?.Invoke(_offers); return; }
            }
            CloseDraft();
        }

        private void CloseDraft()
        {
            _pendingDrafts = 0;
            IsDraftOpen = false;
            Time.timeScale = 1f;
            _input.enabled = true;
            DraftClosed?.Invoke();
        }

        private void BuildOffers()
        {
            _offers.Clear();
            _candidates.Clear();
            foreach (var u in _upgradePool)
                if (u != null && StacksOf(u) < u.MaxStacks && (u.Prerequisite == null || StacksOf(u.Prerequisite) > 0))
                    _candidates.Add(u);

            // Weighted by rarity, without repeats: rarer cards turn up less often.
            while (_offers.Count < _choicesPerDraft && _candidates.Count > 0)
            {
                int i = PickWeightedIndex();
                _offers.Add(_candidates[i]);
                _candidates.RemoveAt(i);
            }
        }

        private float WeightOf(UpgradeData u) => _rarities != null ? _rarities.WeightOf(u.Rarity) : 1f;

        private int PickWeightedIndex()
        {
            float total = 0f;
            for (int i = 0; i < _candidates.Count; i++) total += WeightOf(_candidates[i]);
            if (total <= 0f) return UnityEngine.Random.Range(0, _candidates.Count);

            float roll = UnityEngine.Random.value * total;
            for (int i = 0; i < _candidates.Count; i++)
            {
                roll -= WeightOf(_candidates[i]);
                if (roll <= 0f) return i;
            }
            return _candidates.Count - 1;
        }
    }
}

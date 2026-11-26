using System;
using NeonCaliber.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NeonCaliber.UI
{
    /// <summary>One clickable upgrade card. Display only — reports clicks to whoever bound it.</summary>
    public class UpgradeCardView : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _description;
        [SerializeField] private TMP_Text _stacks;

        [Tooltip("Optional. Dims the card while it can't be picked yet.")]
        [SerializeField] private CanvasGroup _group;
        [SerializeField, Range(0f, 1f)] private float _lockedAlpha = 0.45f;

        private UpgradeData _upgrade;
        private Action<UpgradeData> _onPicked;

        public Button Button => _button;

        public void SetInteractable(bool value)
        {
            _button.interactable = value;
            if (_group != null) _group.alpha = value ? 1f : _lockedAlpha;
        }

        private void Awake() => _button.onClick.AddListener(() => _onPicked?.Invoke(_upgrade));

        public void Bind(UpgradeData upgrade, int currentStacks, UpgradeRarityTable rarities, Action<UpgradeData> onPicked)
        {
            _upgrade = upgrade;
            _onPicked = onPicked;
            _title.text = upgrade.Title;
            _title.color = rarities != null ? rarities.ColorOf(upgrade.Rarity) : Color.white;
            _description.text = upgrade.Description;

            string rarity = rarities != null ? rarities.LabelOf(upgrade.Rarity) : "";
            string count = $"{currentStacks} / {upgrade.MaxStacks}";
            _stacks.text = upgrade.Tree == UpgradeTree.None
                ? $"{rarity}\n{count}"
                : $"{rarity}\n{TreeName(upgrade.Tree)} {ToRoman(upgrade.Tier)}   {count}";
        }

        private static string TreeName(UpgradeTree tree) => tree switch
        {
            UpgradeTree.ReloadTriggers => "RELOAD",
            _ => tree.ToString().ToUpperInvariant()
        };

        private static string ToRoman(int tier) => tier switch { 1 => "I", 2 => "II", 3 => "III", _ => "" };
    }
}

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

        private UpgradeData _upgrade;
        private Action<UpgradeData> _onPicked;

        public Button Button => _button;

        private void Awake() => _button.onClick.AddListener(() => _onPicked?.Invoke(_upgrade));

        public void Bind(UpgradeData upgrade, int currentStacks, Action<UpgradeData> onPicked)
        {
            _upgrade = upgrade;
            _onPicked = onPicked;
            _title.text = upgrade.Title;
            _description.text = upgrade.Description;

            string count = $"{currentStacks} / {upgrade.MaxStacks}";
            _stacks.text = upgrade.Tree == UpgradeTree.None
                ? count
                : $"{upgrade.Tree.ToString().ToUpperInvariant()} {ToRoman(upgrade.Tier)}   {count}";
        }

        private static string ToRoman(int tier) => tier switch { 1 => "I", 2 => "II", 3 => "III", _ => "" };
    }
}

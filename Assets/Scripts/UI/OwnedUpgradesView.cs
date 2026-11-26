using System.Text;
using NeonCaliber.Upgrades;
using TMPro;
using UnityEngine;

namespace NeonCaliber.UI
{
    /// <summary>
    /// Lists owned upgrades (rarity-coloured, with stacks) and active synergies.
    /// Compact for the HUD, detailed (with descriptions) for the pause screen. Display only.
    /// </summary>
    public class OwnedUpgradesView : MonoBehaviour
    {
        private const string SynergyColor = "#FEE440";

        [SerializeField] private UpgradeManager _upgrades;
        [Tooltip("Optional. Adds active synergies to the list.")]
        [SerializeField] private SynergyEvaluator _synergies;
        [SerializeField] private TMP_Text _label;
        [Tooltip("Show each upgrade's description (pause screen).")]
        [SerializeField] private bool _detailed;
        [Tooltip("Text shown when nothing is owned yet.")]
        [SerializeField] private string _emptyText = "";

        private readonly StringBuilder _builder = new StringBuilder(512);

        private void OnEnable()
        {
            _upgrades.UpgradeChosen += OnChanged;
            if (_synergies != null) _synergies.SynergyActivated += OnChanged;
            Refresh();
        }

        private void OnDisable()
        {
            _upgrades.UpgradeChosen -= OnChanged;
            if (_synergies != null) _synergies.SynergyActivated -= OnChanged;
        }

        private void OnChanged(UpgradeData _) => Refresh();
        private void OnChanged(SynergyData _) => Refresh();

        // Rebuilt only when an upgrade is picked, never per frame.
        public void Refresh()
        {
            _builder.Clear();
            UpgradeRarityTable rarities = _upgrades.Rarities;

            foreach (var u in _upgrades.Owned)
            {
                string color = rarities != null ? "#" + ColorUtility.ToHtmlStringRGB(rarities.ColorOf(u.Rarity)) : "#E0D7FF";
                _builder.Append("<color=").Append(color).Append('>').Append(u.Title).Append("</color>");
                if (u.MaxStacks > 1) _builder.Append(" x").Append(_upgrades.StacksOf(u));
                if (_detailed) _builder.Append("  <color=#E0D7FF><size=75%>").Append(u.Description).Append("</size></color>");
                _builder.Append('\n');
            }

            if (_synergies != null)
                foreach (var s in _synergies.Active)
                {
                    _builder.Append("<color=").Append(SynergyColor).Append(">* ").Append(s.Title).Append("</color>");
                    if (_detailed) _builder.Append("  <color=#E0D7FF><size=75%>").Append(s.Description).Append("</size></color>");
                    _builder.Append('\n');
                }

            _label.text = _builder.Length > 0 ? _builder.ToString() : _emptyText;
        }
    }
}

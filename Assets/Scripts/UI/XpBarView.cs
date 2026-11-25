using NeonCaliber.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NeonCaliber.UI
{
    /// <summary>XP fill bar and level label. Display only — listens to PlayerExperience.</summary>
    public class XpBarView : MonoBehaviour
    {
        [SerializeField] private PlayerExperience _experience;
        [Tooltip("Image with Type = Filled, Fill Method = Horizontal.")]
        [SerializeField] private Image _fill;
        [SerializeField] private TMP_Text _levelLabel;

        private void OnEnable() => _experience.Changed += Refresh;
        private void OnDisable() => _experience.Changed -= Refresh;

        private void Start() => Refresh(_experience.Xp, _experience.XpToNext, _experience.Level);

        private void Refresh(int xp, int needed, int level)
        {
            _fill.fillAmount = needed > 0 ? (float)xp / needed : 0f;
            _levelLabel.SetText("LVL {0}", level);
        }
    }
}

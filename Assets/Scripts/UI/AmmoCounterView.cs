using NeonCaliber.Combat;
using TMPro;
using UnityEngine;

namespace NeonCaliber.UI
{
    /// <summary>Shows "current / max" ammo. Display only — listens to WeaponController.</summary>
    public class AmmoCounterView : MonoBehaviour
    {
        [SerializeField] private WeaponController _weapon;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Color _normalColor = new Color32(0xE0, 0xD7, 0xFF, 0xFF); // Cyber Lavender
        [SerializeField] private Color _emptyColor = new Color32(0xFF, 0x2A, 0x85, 0xFF);  // Neon Magenta

        private void OnEnable() => _weapon.AmmoChanged += Refresh;
        private void OnDisable() => _weapon.AmmoChanged -= Refresh;

        private void Start() => Refresh(_weapon.Ammo, _weapon.MagazineSize);

        private void Refresh(int ammo, int max)
        {
            _label.SetText("{0} / {1}", (float)ammo, (float)max);
            _label.color = ammo > 0 ? _normalColor : _emptyColor;
        }
    }
}

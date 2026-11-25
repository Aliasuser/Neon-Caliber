using NeonCaliber.Combat;
using UnityEngine;

namespace NeonCaliber.UI
{
    /// <summary>World-space bar that fills while the weapon reloads. Hidden otherwise. Display only.</summary>
    public class ReloadBarView : MonoBehaviour
    {
        [SerializeField] private WeaponController _weapon;
        [Tooltip("Child holding the bar sprites; toggled on while reloading.")]
        [SerializeField] private GameObject _visual;
        [Tooltip("Fill sprite, pivot on its left edge; X scale = progress.")]
        [SerializeField] private Transform _fill;

        private float _fullWidth;

        private void Awake()
        {
            _fullWidth = _fill.localScale.x;
            _visual.SetActive(false);
        }

        private void LateUpdate()
        {
            bool reloading = _weapon.IsReloading;
            if (_visual.activeSelf != reloading) _visual.SetActive(reloading);
            if (!reloading) return;

            Vector3 scale = _fill.localScale;
            scale.x = _fullWidth * _weapon.ReloadProgress;
            _fill.localScale = scale;
        }
    }
}

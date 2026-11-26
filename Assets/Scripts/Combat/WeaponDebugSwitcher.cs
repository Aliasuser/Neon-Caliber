using NeonCaliber.Player;
using UnityEngine;

namespace NeonCaliber.Combat
{
    /// <summary>Dev/test: number keys 1-3 equip the weapons in Slots. Ignored while the game is paused.</summary>
    public class WeaponDebugSwitcher : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private WeaponController _weapon;
        [SerializeField] private WeaponData[] _slots;

        private void OnEnable() => _input.WeaponSlotPressed += OnSlotPressed;
        private void OnDisable() => _input.WeaponSlotPressed -= OnSlotPressed;

        private void OnSlotPressed(int slot)
        {
            if (Time.timeScale <= 0f || slot < 0 || slot >= _slots.Length) return;
            _weapon.Equip(_slots[slot]);
        }
    }
}

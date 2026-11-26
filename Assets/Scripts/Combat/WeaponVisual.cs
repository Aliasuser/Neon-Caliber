using NeonCaliber.Player;
using UnityEngine;

namespace NeonCaliber.Combat
{
    /// <summary>Shows the equipped weapon's gun sprite on the aim pivot and flashes the muzzle. Display only.</summary>
    public class WeaponVisual : MonoBehaviour
    {
        private const float AimUpThreshold = 0.5f;

        [SerializeField] private WeaponController _weapon;
        [SerializeField] private PlayerAim _aim;
        [SerializeField] private SpriteRenderer _gun;
        [SerializeField] private Transform _muzzle;
        [SerializeField] private SpriteRenderer _flash;
        [Tooltip("Optional. The gun sorts just in front of / behind this renderer.")]
        [SerializeField] private SpriteRenderer _body;

        private WeaponData _data;
        private float _flashEnd;

        private void OnEnable()
        {
            _weapon.WeaponEquipped += OnWeaponEquipped;
            _weapon.Fired += OnFired;
        }

        private void OnDisable()
        {
            _weapon.WeaponEquipped -= OnWeaponEquipped;
            _weapon.Fired -= OnFired;
        }

        // The first Equip happens in WeaponController.Awake, before this component subscribes.
        private void Start() => OnWeaponEquipped(_weapon.Current);

        private void OnWeaponEquipped(WeaponData data)
        {
            _data = data;
            _gun.sprite = data.GunSprite;
            _gun.transform.localScale = Vector3.one * data.GunScale;
            _gun.flipX = data.GunSpriteFacesLeft;
            _flash.sprite = data.MuzzleFlashSprite;
            // Small flash just beyond the barrel tip (the Muzzle point).
            _flash.transform.localScale = Vector3.one * data.MuzzleFlashScale;
            float halfWidth = data.MuzzleFlashSprite != null ? data.MuzzleFlashSprite.bounds.extents.x : 0f;
            _flash.transform.localPosition = new Vector3(halfWidth * data.MuzzleFlashScale, 0f, 0f);
            _flash.enabled = false;
        }

        private void OnFired()
        {
            if (_data.MuzzleFlashSprite == null) return;
            _flash.enabled = true;
            _flashEnd = Time.time + _data.MuzzleFlashDuration;
        }

        private void LateUpdate()
        {
            if (_data == null) return;

            Vector2 aim = _aim.AimDirection;
            bool flip = aim.x < 0f; // keep the gun upright when aiming left
            float sign = flip ? -1f : 1f;
            _gun.flipY = flip;
            _gun.transform.localPosition = new Vector3(_data.GunOffset.x, _data.GunOffset.y * sign, 0f);
            _muzzle.localPosition = new Vector3(_data.MuzzleOffset.x, _data.MuzzleOffset.y * sign, 0f);
            if (_body != null) _gun.sortingOrder = _body.sortingOrder + (aim.y > AimUpThreshold ? -1 : 1);
            if (_flash.enabled && Time.time >= _flashEnd) _flash.enabled = false;
        }
    }
}

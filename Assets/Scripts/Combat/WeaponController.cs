using System;
using NeonCaliber.Core;
using NeonCaliber.Player;
using NeonCaliber.Utilities;
using UnityEngine;

namespace NeonCaliber.Combat
{
    /// <summary>Fire rate, magazine and reload for the equipped weapon. Spawns pooled projectiles.</summary>
    public class WeaponController : MonoBehaviour
    {
        [SerializeField] private WeaponData _weapon;
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private PlayerAim _aim;
        [SerializeField] private Transform _muzzle;

        private ComponentPool<Projectile> _pool;
        private Action<Projectile> _releaseToPool;
        private float _nextShotTime;
        private float _lastShotTime = float.NegativeInfinity;
        private float _reloadEndTime;

        /// <summary>(current ammo, magazine size) — for HUD.</summary>
        public event Action<int, int> AmmoChanged;

        public int Ammo { get; private set; }
        public int MagazineSize => _weapon.MagazineSize;
        public bool IsReloading { get; private set; }
        /// <summary>0..1 while reloading.</summary>
        public float ReloadProgress => IsReloading
            ? 1f - Mathf.Clamp01((_reloadEndTime - Time.time) / _weapon.ReloadTime)
            : 0f;

        /// <summary>True while the trigger is held with a loaded weapon, or briefly after the last shot.</summary>
        public bool IsFiring =>
            (_input.FireHeld && !IsReloading) || Time.time - _lastShotTime <= _weapon.FiringSlowdownLinger;

        public float MoveSpeedMultiplier => IsFiring ? _weapon.FiringMoveSpeedMultiplier : 1f;

        private void Awake()
        {
            var poolRoot = new GameObject($"Pool_{_weapon.ProjectilePrefab.name}").transform;
            _pool = new ComponentPool<Projectile>(_weapon.ProjectilePrefab, poolRoot);
            _releaseToPool = _pool.Release;
            Ammo = _weapon.MagazineSize;
        }

        private void OnEnable() => _input.ReloadPressed += TryStartReload;
        private void OnDisable() => _input.ReloadPressed -= TryStartReload;

        private void Start() => AmmoChanged?.Invoke(Ammo, MagazineSize);

        private void Update()
        {
            if (IsReloading)
            {
                if (Time.time >= _reloadEndTime) FinishReload();
                return;
            }

            if (_input.FireHeld && Time.time >= _nextShotTime) Fire();
        }

        private void Fire()
        {
            _nextShotTime = Time.time + 1f / _weapon.FireRate;
            _lastShotTime = Time.time;

            Vector2 origin = _muzzle.position;
            for (int i = 0; i < _weapon.ProjectilesPerShot; i++)
            {
                float offset = UnityEngine.Random.Range(-0.5f, 0.5f) * _weapon.SpreadDegrees;
                Vector2 direction = Quaternion.Euler(0f, 0f, offset) * _aim.AimDirection;
                _pool.Get().Launch(origin, direction, _weapon.ProjectileSpeed, _weapon.Damage,
                    _weapon.ProjectileLifetime, transform.root, _releaseToPool);
                CombatEvents.RaiseShotFired(origin, direction);
            }

            Ammo--;
            AmmoChanged?.Invoke(Ammo, MagazineSize);
            if (Ammo <= 0) TryStartReload();
        }

        private void TryStartReload()
        {
            if (IsReloading || Ammo >= _weapon.MagazineSize) return;
            IsReloading = true;
            _reloadEndTime = Time.time + _weapon.ReloadTime;
            CombatEvents.RaiseReloadStarted(_weapon.ReloadTime);
        }

        private void FinishReload()
        {
            IsReloading = false;
            Ammo = _weapon.MagazineSize;
            AmmoChanged?.Invoke(Ammo, MagazineSize);
            CombatEvents.RaiseReloadFinished();
        }
    }
}

using System;
using NeonCaliber.Core;
using NeonCaliber.Player;
using NeonCaliber.Upgrades;
using NeonCaliber.Utilities;
using UnityEngine;

namespace NeonCaliber.Combat
{
    /// <summary>Fire rate, magazine and reload for the equipped weapon. Spawns pooled projectiles. Applies PlayerStats bonuses.</summary>
    public class WeaponController : MonoBehaviour
    {
        [SerializeField] private WeaponData _weapon;
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private PlayerAim _aim;
        [SerializeField] private Transform _muzzle;
        [Tooltip("Optional. Upgrade bonuses; without it the weapon uses its base data.")]
        [SerializeField] private PlayerStats _stats;

        private ComponentPool<Projectile> _pool;
        private Action<Projectile> _releaseToPool;
        private float _nextShotTime;
        private float _lastShotTime = float.NegativeInfinity;
        private float _reloadEndTime;
        private float _reloadDuration = 1f;

        /// <summary>(current ammo, magazine size) — for HUD.</summary>
        public event Action<int, int> AmmoChanged;

        public int Ammo { get; private set; }
        public int MagazineSize => _weapon.MagazineSize + Mathf.RoundToInt(Flat(StatType.MagazineSize));
        public bool IsReloading { get; private set; }
        /// <summary>0..1 while reloading.</summary>
        public float ReloadProgress => IsReloading
            ? 1f - Mathf.Clamp01((_reloadEndTime - Time.time) / _reloadDuration)
            : 0f;

        /// <summary>True while the trigger is held with a loaded weapon, or briefly after the last shot.</summary>
        public bool IsFiring =>
            (_input.FireHeld && !IsReloading) || Time.time - _lastShotTime <= _weapon.FiringSlowdownLinger;

        public float MoveSpeedMultiplier => IsFiring ? _weapon.FiringMoveSpeedMultiplier : 1f;

        private float Mult(StatType stat) => _stats != null ? _stats.Multiplier(stat) : 1f;
        private float Flat(StatType stat) => _stats != null ? _stats.Flat(stat) : 0f;

        private void Awake()
        {
            var poolRoot = new GameObject($"Pool_{_weapon.ProjectilePrefab.name}").transform;
            _pool = new ComponentPool<Projectile>(_weapon.ProjectilePrefab, poolRoot);
            _releaseToPool = _pool.Release;
            Ammo = MagazineSize;
        }

        private void OnEnable()
        {
            _input.ReloadPressed += TryStartReload;
            if (_stats != null) _stats.Changed += OnStatChanged;
        }

        private void OnDisable()
        {
            _input.ReloadPressed -= TryStartReload;
            if (_stats != null) _stats.Changed -= OnStatChanged;
        }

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
            _nextShotTime = Time.time + 1f / (_weapon.FireRate * Mult(StatType.FireRate));
            _lastShotTime = Time.time;

            float damage = _weapon.Damage * Mult(StatType.Damage);
            float speed = _weapon.ProjectileSpeed * Mult(StatType.ProjectileSpeed);
            Vector2 origin = _muzzle.position;
            int count = Mathf.Max(1, _weapon.ProjectilesPerShot + Mathf.RoundToInt(Flat(StatType.ProjectileCount)));
            for (int i = 0; i < count; i++)
            {
                // Evenly fanned around the aim direction, plus a little random spread.
                float fan = (i - (count - 1) * 0.5f) * _weapon.FanAngleStep;
                float offset = fan + UnityEngine.Random.Range(-0.5f, 0.5f) * _weapon.SpreadDegrees;
                Vector2 direction = Quaternion.Euler(0f, 0f, offset) * _aim.AimDirection;
                _pool.Get().Launch(origin, direction, speed, damage, _weapon.ProjectileLifetime, transform.root, _releaseToPool);
                CombatEvents.RaiseShotFired(origin, direction);
            }

            Ammo--;
            AmmoChanged?.Invoke(Ammo, MagazineSize);
            if (Ammo <= 0) TryStartReload();
        }

        private void TryStartReload()
        {
            if (IsReloading || Ammo >= MagazineSize) return;
            IsReloading = true;
            _reloadDuration = _weapon.ReloadTime / Mult(StatType.ReloadSpeed);
            _reloadEndTime = Time.time + _reloadDuration;
            CombatEvents.RaiseReloadStarted(_reloadDuration);
        }

        private void FinishReload()
        {
            IsReloading = false;
            Ammo = MagazineSize;
            AmmoChanged?.Invoke(Ammo, MagazineSize);
            CombatEvents.RaiseReloadFinished();
        }

        private void OnStatChanged(StatType stat, float amount)
        {
            if (stat != StatType.MagazineSize) return;
            // Bigger magazine: grant the extra rounds now (they'd otherwise wait for the next reload).
            if (!IsReloading) Ammo = Mathf.Min(MagazineSize, Ammo + Mathf.RoundToInt(amount));
            AmmoChanged?.Invoke(Ammo, MagazineSize);
        }
    }
}

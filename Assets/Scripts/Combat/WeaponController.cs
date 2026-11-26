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
        private const float SwapDelay = 0.15f;

        [Tooltip("Fallback weapon when no Character is set.")]
        [SerializeField] private WeaponData _weapon;
        [Tooltip("Optional. Its StartingWeapon is equipped at start.")]
        [SerializeField] private CharacterData _character;
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private PlayerAim _aim;
        [SerializeField] private Transform _muzzle;
        [Tooltip("Optional. Upgrade bonuses; without it the weapon uses its base data.")]
        [SerializeField] private PlayerStats _stats;

        private ComponentPool<Projectile> _pool;
        private Action<Projectile> _releaseToPool;
        private WeaponData _current;
        private float _nextShotTime;
        private float _lastShotTime = float.NegativeInfinity;
        private float _reloadEndTime;
        private float _reloadDuration = 1f;
        private float _nextRoundTime;

        /// <summary>(current ammo, magazine size) — for HUD.</summary>
        public event Action<int, int> AmmoChanged;
        public event Action<WeaponData> WeaponEquipped;
        /// <summary>Once per trigger pull (not per projectile) — muzzle flash.</summary>
        public event Action Fired;

        public WeaponData Current => _current;
        public int Ammo { get; private set; }
        public int MagazineSize => _current.MagazineSize + Mathf.RoundToInt(Flat(StatType.MagazineSize));
        public bool IsReloading { get; private set; }
        /// <summary>0..1 while reloading.</summary>
        public float ReloadProgress => IsReloading
            ? 1f - Mathf.Clamp01((_reloadEndTime - Time.time) / _reloadDuration)
            : 0f;

        /// <summary>True while the trigger is held with a loaded weapon, or briefly after the last shot.</summary>
        public bool IsFiring =>
            (_input.FireHeld && !IsReloading) || Time.time - _lastShotTime <= _current.FiringSlowdownLinger;

        public float MoveSpeedMultiplier => IsFiring ? _current.FiringMoveSpeedMultiplier : 1f;

        private float Mult(StatType stat) => _stats != null ? _stats.Multiplier(stat) : 1f;
        private float Flat(StatType stat) => _stats != null ? _stats.Flat(stat) : 0f;

        private void Awake()
        {
            bool hasStarting = _character != null && _character.StartingWeapon != null;
            Equip(hasStarting ? _character.StartingWeapon : _weapon);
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

        /// <summary>Swap weapons: fresh magazine; any reload is cancelled silently (no ReloadFinished).</summary>
        public void Equip(WeaponData data)
        {
            if (data == null || data == _current) return;

            _current = data;
            _pool = SharedPool.Get(data.ProjectilePrefab);
            _releaseToPool = _pool.Release; // one delegate per equip, never per shot
            IsReloading = false;
            Ammo = MagazineSize;
            _nextShotTime = Time.time + SwapDelay;
            WeaponEquipped?.Invoke(data);
            AmmoChanged?.Invoke(Ammo, MagazineSize);
        }

        private void Update()
        {
            if (IsReloading)
            {
                TickPerRoundReload();
                if (Time.time >= _reloadEndTime) FinishReload();
                return;
            }

            bool trigger = _current.Automatic ? _input.FireHeld : _input.FirePressedThisFrame;
            if (trigger && Time.time >= _nextShotTime) Fire();
        }

        private void Fire()
        {
            _nextShotTime = Time.time + 1f / (_current.FireRate * Mult(StatType.FireRate));
            _lastShotTime = Time.time;

            float damage = _current.Damage * Mult(StatType.Damage);
            float baseSpeed = _current.ProjectileSpeed * Mult(StatType.ProjectileSpeed);
            Vector2 origin = _muzzle.position;
            int bonus = Mathf.RoundToInt(Flat(StatType.ProjectileCount)) * _current.PelletsPerProjectileBonus;
            int count = Mathf.Max(1, _current.ProjectilesPerShot + bonus);
            float step = count > 1 ? Mathf.Min(_current.FanAngleStep, _current.MaxFanDegrees / (count - 1)) : 0f;
            for (int i = 0; i < count; i++)
            {
                // Evenly fanned around the aim direction, plus a little random spread.
                float fan = (i - (count - 1) * 0.5f) * step;
                float offset = fan + UnityEngine.Random.Range(-0.5f, 0.5f) * _current.SpreadDegrees;
                Vector2 direction = Quaternion.Euler(0f, 0f, offset) * _aim.AimDirection;
                float speed = baseSpeed * (1f + UnityEngine.Random.Range(-_current.SpeedJitter, _current.SpeedJitter));

                Projectile bullet = _pool.Get(origin);
                bullet.transform.localScale = Vector3.one; // shared pool: Splinter shards may have shrunk it
                bullet.Launch(origin, direction, speed, damage, _current.ProjectileLifetime, transform, _releaseToPool);
            }

            CombatEvents.RaiseShotFired(origin, _aim.AimDirection);
            Fired?.Invoke();

            Ammo--;
            AmmoChanged?.Invoke(Ammo, MagazineSize);
            if (Ammo <= 0) TryStartReload();
        }

        private void TryStartReload()
        {
            if (IsReloading || Ammo >= MagazineSize) return;
            IsReloading = true;

            float speed = Mult(StatType.ReloadSpeed);
            bool perRound = _current.Reload == WeaponData.ReloadStyle.PerRound;
            float perRoundTime = perRound ? _current.PerRoundTime / speed : 0f;
            _reloadDuration = _current.ReloadTime / speed + perRoundTime * (MagazineSize - Ammo);
            _reloadEndTime = Time.time + _reloadDuration;
            _nextRoundTime = Time.time + _current.ReloadTime / speed + perRoundTime;
            CombatEvents.RaiseReloadStarted(_reloadDuration);
        }

        // Shell-by-shell weapons gain a round at a time; ReloadStarted/Finished still fire once per reload.
        private void TickPerRoundReload()
        {
            if (_current.Reload != WeaponData.ReloadStyle.PerRound) return;

            float perRoundTime = _current.PerRoundTime / Mult(StatType.ReloadSpeed);
            while (Ammo < MagazineSize && Time.time >= _nextRoundTime)
            {
                Ammo++;
                _nextRoundTime += perRoundTime;
                AmmoChanged?.Invoke(Ammo, MagazineSize);
            }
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

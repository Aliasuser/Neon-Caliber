using System;
using NeonCaliber.Combat;
using NeonCaliber.Utilities;
using UnityEngine;

namespace NeonCaliber.Enemies
{
    /// <summary>
    /// In range and off cooldown: stops for a short wind-up, then fires one pooled projectile at the player's current position.
    /// </summary>
    public class RangedAttacker : MonoBehaviour
    {
        private const string PlayerTag = "Player";

        [SerializeField] private RangedAttackData _attack;
        [SerializeField] private EnemyChaser _chaser;
        [SerializeField] private Health _health;

        private ComponentPool<Projectile> _pool;
        private Action<Projectile> _releaseToPool;
        private float _nextAttackTime;
        private float _fireTime = -1f;

        public bool IsWindingUp => _fireTime >= 0f;

        private void Awake()
        {
            _pool = SharedPool.Get(_attack.ProjectilePrefab);
            _releaseToPool = _pool.Release;
        }

        private void OnEnable()
        {
            _fireTime = -1f;
            _nextAttackTime = Time.time + UnityEngine.Random.Range(0.5f, _attack.Cooldown); // desync groups
        }

        private void Update()
        {
            if (_health.IsDead || _chaser.Target == null)
            {
                if (IsWindingUp) EndAttack();
                return;
            }

            if (IsWindingUp)
            {
                if (Time.time >= _fireTime) Fire();
                return;
            }

            if (Time.time < _nextAttackTime) return;
            Vector2 toTarget = (Vector2)(_chaser.Target.position - transform.position);
            if (toTarget.sqrMagnitude <= _attack.Range * _attack.Range) BeginWindUp();
        }

        private void BeginWindUp()
        {
            _fireTime = Time.time + _attack.WindUpTime;
            _chaser.Halted = true;
        }

        private void Fire()
        {
            Vector2 origin = transform.position;
            Vector2 toTarget = (Vector2)_chaser.Target.position - origin;
            if (toTarget.sqrMagnitude > 0.0001f)
            {
                _pool.Get(origin).Launch(origin, toTarget.normalized, _attack.ProjectileSpeed, _attack.Damage,
                    _attack.ProjectileLifetime, transform.root, _releaseToPool, PlayerTag);
                Core.CombatEvents.RaiseEnemyProjectileFired(origin);
            }
            EndAttack();
            _nextAttackTime = Time.time + _attack.Cooldown;
        }

        private void EndAttack()
        {
            _fireTime = -1f;
            _chaser.Halted = false;
        }
    }
}

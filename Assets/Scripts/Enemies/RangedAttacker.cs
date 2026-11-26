using System;
using NeonCaliber.Combat;
using NeonCaliber.Utilities;
using UnityEngine;

namespace NeonCaliber.Enemies
{
    /// <summary>
    /// In range and off cooldown: stops, shows an aim line (aim locked), then fires one pooled projectile at the player.
    /// </summary>
    public class RangedAttacker : MonoBehaviour
    {
        private const string PlayerTag = "Player";

        [SerializeField] private RangedAttackData _attack;
        [SerializeField] private EnemyChaser _chaser;
        [SerializeField] private Health _health;
        [SerializeField] private LineRenderer _aimLine;

        private ComponentPool<Projectile> _pool;
        private Action<Projectile> _releaseToPool;
        private float _nextAttackTime;
        private float _fireTime = -1f;
        private Vector2 _aimDirection;

        public bool IsTelegraphing => _fireTime >= 0f;

        private void Awake()
        {
            _pool = SharedPool.Get(_attack.ProjectilePrefab);
            _releaseToPool = _pool.Release;
        }

        private void OnEnable()
        {
            _fireTime = -1f;
            _nextAttackTime = Time.time + UnityEngine.Random.Range(0.5f, _attack.Cooldown); // desync groups
            _aimLine.enabled = false;
        }

        private void OnDisable() => _aimLine.enabled = false;

        private void Update()
        {
            if (_health.IsDead || _chaser.Target == null)
            {
                if (IsTelegraphing) Cancel();
                return;
            }

            if (IsTelegraphing)
            {
                DrawAimLine();
                if (Time.time >= _fireTime) Fire();
                return;
            }

            if (Time.time < _nextAttackTime) return;
            Vector2 toTarget = (Vector2)(_chaser.Target.position - transform.position);
            if (toTarget.sqrMagnitude <= _attack.Range * _attack.Range) BeginTelegraph(toTarget.normalized);
        }

        private void BeginTelegraph(Vector2 direction)
        {
            _aimDirection = direction;
            _fireTime = Time.time + _attack.TelegraphTime;
            _chaser.Halted = true;
            _aimLine.enabled = true;
            DrawAimLine();
        }

        private void DrawAimLine()
        {
            Vector3 start = transform.position;
            _aimLine.SetPosition(0, start);
            _aimLine.SetPosition(1, start + (Vector3)(_aimDirection * _attack.Range));
        }

        private void Fire()
        {
            Vector2 origin = transform.position;
            _pool.Get(origin).Launch(origin, _aimDirection, _attack.ProjectileSpeed, _attack.Damage,
                _attack.ProjectileLifetime, transform.root, _releaseToPool, PlayerTag);
            Cancel();
            _nextAttackTime = Time.time + _attack.Cooldown;
        }

        private void Cancel()
        {
            _fireTime = -1f;
            _aimLine.enabled = false;
            _chaser.Halted = false;
        }
    }
}

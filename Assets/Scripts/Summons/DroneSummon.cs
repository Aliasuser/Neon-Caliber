using System;
using NeonCaliber.Combat;
using NeonCaliber.Player;
using NeonCaliber.Upgrades;
using NeonCaliber.Utilities;
using UnityEngine;

namespace NeonCaliber.Summons
{
    /// <summary>Summon: hovers beside the player and fires at the nearest enemy in range.</summary>
    public class DroneSummon : MonoBehaviour
    {
        private const string PlayerTag = "Player";

        [SerializeField] private Projectile _bulletPrefab;
        [SerializeField] private Vector2 _offset = new Vector2(-0.9f, 0.9f);
        [SerializeField, Min(0.1f)] private float _followSharpness = 8f;
        [SerializeField, Min(0.1f)] private float _bobAmount = 0.12f;
        [Header("Attack")]
        [SerializeField, Min(0.5f)] private float _range = 7f;
        [SerializeField, Min(0.1f)] private float _fireInterval = 1f;
        [Tooltip("Base damage; scaled by the player's Damage upgrades.")]
        [SerializeField, Min(0f)] private float _damage = 8f;
        [SerializeField, Min(0.1f)] private float _bulletSpeed = 14f;
        [SerializeField, Min(0.05f)] private float _bulletLifetime = 0.8f;
        [SerializeField, Min(0.1f)] private float _bulletScale = 0.8f;

        private Transform _player;
        private PlayerStats _stats;
        private ComponentPool<Projectile> _pool;
        private Action<Projectile> _releaseToPool;
        private float _nextShot;

        private void Awake()
        {
            var player = GameObject.FindWithTag(PlayerTag);
            _player = player.transform;
            _stats = player.GetComponent<PlayerStats>();
            _pool = SharedPool.Get(_bulletPrefab);
            _releaseToPool = _pool.Release;
            transform.position = (Vector2)_player.position + _offset;
        }

        private void Update()
        {
            // Follow with a little lag and a gentle bob.
            Vector2 goal = (Vector2)_player.position + _offset + Vector2.up * (Mathf.Sin(Time.time * 3f) * _bobAmount);
            transform.position = Vector2.Lerp(transform.position, goal, 1f - Mathf.Exp(-_followSharpness * Time.deltaTime));

            if (Time.time < _nextShot) return;
            Transform target = SummonTargeting.Nearest(transform.position, _range);
            if (target == null) return;

            _nextShot = Time.time + _fireInterval;
            Fire(((Vector2)(target.position - transform.position)).normalized);
        }

        /// <summary>Fires a ring of bullets around the drone (used by the Drone Barrage synergy).</summary>
        public void FireBurst(int count)
        {
            float offset = UnityEngine.Random.Range(0f, 360f / count);
            for (int i = 0; i < count; i++)
            {
                float angle = (offset + i * 360f / count) * Mathf.Deg2Rad;
                Fire(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)));
            }
        }

        private void Fire(Vector2 direction)
        {
            Vector2 origin = transform.position;
            float damage = _damage * (_stats != null ? _stats.Multiplier(StatType.Damage) : 1f);
            Projectile bullet = _pool.Get(origin);
            bullet.transform.localScale = Vector3.one * _bulletScale;
            bullet.Launch(origin, direction, _bulletSpeed, damage, _bulletLifetime, _player, _releaseToPool);
            bullet.Generation = SummonLink.HitGeneration;
        }
    }
}

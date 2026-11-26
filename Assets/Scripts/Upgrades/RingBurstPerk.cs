using System;
using NeonCaliber.Combat;
using NeonCaliber.Player;
using NeonCaliber.Utilities;
using UnityEngine;

namespace NeonCaliber.Upgrades
{
    /// <summary>Perk: on a trigger, fires a ring of bullets in every direction around the player.</summary>
    public class RingBurstPerk : MonoBehaviour
    {
        private const string PlayerTag = "Player";

        [SerializeField] private PerkTrigger _trigger = PerkTrigger.ReloadFinished;
        [SerializeField] private Projectile _bulletPrefab;
        [SerializeField, Min(1)] private int _count = 8;
        [Tooltip("Base damage per bullet; scaled by the player's Damage upgrades.")]
        [SerializeField, Min(0f)] private float _damage = 10f;
        [SerializeField, Min(0.1f)] private float _speed = 14f;
        [SerializeField, Min(0.05f)] private float _lifetime = 0.8f;

        private Transform _player;
        private PlayerStats _stats;
        private ComponentPool<Projectile> _pool;
        private Action<Projectile> _releaseToPool;
        private Action<float> _startedHandler;
        private Action _finishedHandler;

        private void Awake()
        {
            var player = GameObject.FindWithTag(PlayerTag);
            _player = player.transform;
            _stats = player.GetComponent<PlayerStats>();
            _pool = SharedPool.Get(_bulletPrefab);
            _releaseToPool = _pool.Release;
        }

        private void OnEnable() => PerkTriggers.Subscribe(_trigger, Fire, ref _startedHandler, ref _finishedHandler);
        private void OnDisable() => PerkTriggers.Unsubscribe(ref _startedHandler, ref _finishedHandler);

        private void Fire()
        {
            Vector2 origin = _player.position;
            float damage = _damage * (_stats != null ? _stats.Multiplier(StatType.Damage) : 1f);
            float speed = _speed * (_stats != null ? _stats.Multiplier(StatType.ProjectileSpeed) : 1f);
            float offset = UnityEngine.Random.Range(0f, 360f / _count); // vary the ring each time

            for (int i = 0; i < _count; i++)
            {
                float angle = (offset + i * 360f / _count) * Mathf.Deg2Rad;
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Projectile bullet = _pool.Get(origin);
                bullet.transform.localScale = Vector3.one;
                bullet.Launch(origin, direction, speed, damage, _lifetime, _player.root, _releaseToPool);
                bullet.Generation = 1; // perk-spawned: won't trigger Splinter
            }
        }
    }
}

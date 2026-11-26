using System;
using NeonCaliber.Combat;
using NeonCaliber.Core;
using NeonCaliber.Utilities;
using UnityEngine;

namespace NeonCaliber.Upgrades
{
    /// <summary>Perk: when a weapon bullet hits, it splits into smaller shards that fly on past the target.</summary>
    public class SplitOnHitPerk : MonoBehaviour
    {
        [SerializeField] private Projectile _shardPrefab;
        [SerializeField, Min(1)] private int _shardCount = 2;
        [Tooltip("Total angle the shards spread over, centred on the bullet's direction.")]
        [SerializeField, Range(0f, 180f)] private float _spreadAngle = 50f;
        [SerializeField, Range(0f, 1f)] private float _damageFraction = 0.5f;
        [SerializeField, Range(0.1f, 1.5f)] private float _speedFraction = 0.9f;
        [SerializeField, Min(0.05f)] private float _lifetime = 0.45f;
        [SerializeField, Min(0.1f)] private float _shardScale = 0.7f;

        private ComponentPool<Projectile> _pool;
        private Action<Projectile> _releaseToPool;

        private void Awake()
        {
            _pool = SharedPool.Get(_shardPrefab);
            _releaseToPool = _pool.Release;
        }

        private void OnEnable() => CombatEvents.PlayerProjectileHit += OnHit;
        private void OnDisable() => CombatEvents.PlayerProjectileHit -= OnHit;

        private void OnHit(ProjectileHit hit)
        {
            if (hit.Generation > 0) return; // shards don't split again

            for (int i = 0; i < _shardCount; i++)
            {
                float t = _shardCount == 1 ? 0.5f : (float)i / (_shardCount - 1);
                float angle = Mathf.Lerp(-_spreadAngle * 0.5f, _spreadAngle * 0.5f, t);
                Vector2 direction = Quaternion.Euler(0f, 0f, angle) * hit.Direction;

                Projectile shard = _pool.Get(hit.Position);
                shard.transform.localScale = Vector3.one * _shardScale;
                shard.Launch(hit.Position, direction, hit.Speed * _speedFraction, hit.Damage * _damageFraction,
                    _lifetime, hit.OwnerRoot, _releaseToPool);
                shard.Generation = hit.Generation + 1;
                shard.IgnoreTarget(hit.Target);
            }
        }
    }
}

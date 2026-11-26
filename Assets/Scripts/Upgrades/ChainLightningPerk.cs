using System;
using System.Collections.Generic;
using NeonCaliber.Combat;
using NeonCaliber.Core;
using NeonCaliber.Utilities;
using UnityEngine;

namespace NeonCaliber.Upgrades
{
    /// <summary>Perk: weapon hits arc lightning from the target to the nearest other enemies, hop by hop.</summary>
    public class ChainLightningPerk : MonoBehaviour
    {
        private const string PlayerTag = "Player";
        private static readonly List<Collider2D> Hits = new List<Collider2D>(32);

        [SerializeField] private LightningVfx _vfxPrefab;
        [SerializeField, Min(1)] private int _jumps = 2;
        [Tooltip("Max distance of each hop.")]
        [SerializeField, Min(0.1f)] private float _range = 3f;
        [SerializeField, Range(0f, 2f)] private float _damageFraction = 0.5f;

        private ComponentPool<LightningVfx> _pool;
        private Action<LightningVfx> _releaseToPool;
        private readonly HashSet<Transform> _visited = new HashSet<Transform>();

        private void Awake()
        {
            _pool = SharedPool.Get(_vfxPrefab);
            _releaseToPool = _pool.Release;
        }

        private void OnEnable() => CombatEvents.PlayerProjectileHit += OnHit;
        private void OnDisable() => CombatEvents.PlayerProjectileHit -= OnHit;

        private void OnHit(ProjectileHit hit)
        {
            if (hit.Generation > 0 || hit.Target == null) return; // only weapon bullets start a chain

            float damage = hit.Damage * _damageFraction;
            _visited.Clear();
            _visited.Add(hit.Target);
            Vector2 from = hit.Target.position;

            for (int i = 0; i < _jumps; i++)
            {
                Transform next = NearestEnemy(from);
                if (next == null) break;

                _visited.Add(next);
                _pool.Get(from).Play(from, next.position, _releaseToPool);
                if (next.TryGetComponent(out IDamageable target)) target.TakeDamage(damage);
                from = next.position;
            }
        }

        private Transform NearestEnemy(Vector2 from)
        {
            Physics2D.OverlapCircle(from, _range, ContactFilter2D.noFilter, Hits);
            Transform best = null;
            float bestDistance = float.MaxValue;
            foreach (var c in Hits)
            {
                Transform root = c.Entity();
                if (_visited.Contains(root) || c.CompareTag(PlayerTag) || c.isTrigger) continue;
                if (!root.TryGetComponent(out IDamageable _)) continue;
                float d = ((Vector2)root.position - from).sqrMagnitude;
                if (d < bestDistance) { bestDistance = d; best = root; }
            }
            Hits.Clear();
            return best;
        }
    }
}

using System;
using NeonCaliber.Combat;
using NeonCaliber.Core;
using NeonCaliber.Utilities;
using UnityEngine;

namespace NeonCaliber.Spawning
{
    /// <summary>Plays a pooled blast flash for every CombatEvents.Explosion.</summary>
    public class ExplosionVfxSpawner : MonoBehaviour
    {
        [SerializeField] private ExplosionVfx _vfxPrefab;

        private ComponentPool<ExplosionVfx> _pool;
        private Action<ExplosionVfx> _releaseToPool;

        private void Awake()
        {
            var poolRoot = new GameObject($"Pool_{_vfxPrefab.name}").transform;
            _pool = new ComponentPool<ExplosionVfx>(_vfxPrefab, poolRoot, 8, 64);
            _releaseToPool = _pool.Release;
        }

        private void OnEnable() => CombatEvents.Explosion += OnExplosion;
        private void OnDisable() => CombatEvents.Explosion -= OnExplosion;

        private void OnExplosion(Vector2 position, float radius) => _pool.Get(position).Play(radius, _releaseToPool);
    }
}

using System;
using NeonCaliber.Core;
using NeonCaliber.Player;
using NeonCaliber.Upgrades;
using NeonCaliber.Utilities;
using UnityEngine;

namespace NeonCaliber.Spawning
{
    /// <summary>Drops a pooled XP gem wherever an enemy dies (listens to CombatEvents.EnemyKilled).</summary>
    public class XpGemDropper : MonoBehaviour
    {
        [SerializeField] private XpGem _gemPrefab;
        [SerializeField] private Transform _player;
        [SerializeField] private PlayerExperience _experience;
        [SerializeField] private CharacterData _character;
        [Tooltip("Optional. Pickup-range upgrades.")]
        [SerializeField] private PlayerStats _stats;

        private ComponentPool<XpGem> _pool;
        private Action<XpGem> _releaseToPool;

        private void Awake()
        {
            var poolRoot = new GameObject($"Pool_{_gemPrefab.name}").transform;
            _pool = new ComponentPool<XpGem>(_gemPrefab, poolRoot, 64, 1024);
            _releaseToPool = _pool.Release;
        }

        private void OnEnable() => CombatEvents.EnemyKilled += OnEnemyKilled;
        private void OnDisable() => CombatEvents.EnemyKilled -= OnEnemyKilled;

        private void OnEnemyKilled(Vector2 position, int xpValue)
        {
            if (xpValue <= 0) return;
            float radius = _character.PickupRadius * (_stats != null ? _stats.Multiplier(Upgrades.StatType.PickupRadius) : 1f);
            _pool.Get(position).Init(xpValue, _player, _experience, radius, _releaseToPool);
        }
    }
}

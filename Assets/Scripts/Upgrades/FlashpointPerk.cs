using System.Collections.Generic;
using NeonCaliber.Combat;
using NeonCaliber.Core;
using NeonCaliber.Player;
using NeonCaliber.Utilities;
using UnityEngine;

namespace NeonCaliber.Upgrades
{
    /// <summary>Perk: enemies that die while burning explode, damaging and igniting enemies around them.</summary>
    public class FlashpointPerk : MonoBehaviour
    {
        private const string PlayerTag = "Player";
        private static readonly List<Collider2D> Hits = new List<Collider2D>(32);

        [SerializeField, Min(0.1f)] private float _radius = 1.6f;
        [SerializeField, Min(0f)] private float _damage = 15f;
        [Header("Spread Burn")]
        [SerializeField, Min(0f)] private float _burnTickDamage = 3f;
        [SerializeField, Min(0.05f)] private float _burnInterval = 0.5f;
        [SerializeField, Min(0.1f)] private float _burnDuration = 2f;

        private PlayerStats _stats;

        private void Awake() => _stats = GameObject.FindWithTag(PlayerTag).GetComponent<PlayerStats>();
        private float DamageMultiplier => _stats != null ? _stats.Multiplier(StatType.Damage) : 1f;

        private void OnEnable() => CombatEvents.BurningEnemyDied += OnBurningEnemyDied;
        private void OnDisable() => CombatEvents.BurningEnemyDied -= OnBurningEnemyDied;

        private void OnBurningEnemyDied(Vector2 position)
        {
            Physics2D.OverlapCircle(position, _radius, ContactFilter2D.noFilter, Hits);
            // Copy first: damage can kill and chain into more explosions (re-entering this method).
            var targets = new List<Transform>(Hits.Count);
            foreach (var c in Hits)
                if (!c.CompareTag(PlayerTag) && !c.isTrigger && c.TryGetComponent(out IDamageable _)) targets.Add(c.Entity());
            Hits.Clear();

            CombatEvents.RaiseExplosion(position, _radius);
            float multiplier = DamageMultiplier;
            foreach (var t in targets)
            {
                if (t == null || !t.gameObject.activeInHierarchy) continue;
                IgnitePerk.Apply(t, _burnTickDamage * multiplier, _burnInterval, _burnDuration);
                if (t.TryGetComponent(out IDamageable target)) target.TakeDamage(_damage * multiplier);
            }
        }
    }
}

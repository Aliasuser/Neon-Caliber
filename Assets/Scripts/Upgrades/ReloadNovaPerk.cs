using System.Collections.Generic;
using NeonCaliber.Combat;
using NeonCaliber.Core;
using NeonCaliber.Player;
using NeonCaliber.Utilities;
using UnityEngine;

namespace NeonCaliber.Upgrades
{
    /// <summary>Perk: starting a reload releases a shockwave that damages enemies around the player.</summary>
    public class ReloadNovaPerk : MonoBehaviour
    {
        private const string PlayerTag = "Player";
        private static readonly List<Collider2D> Hits = new List<Collider2D>(32);

        [SerializeField, Min(0.1f)] private float _radius = 2.5f;
        [Tooltip("Base damage; scaled by the player's Damage upgrades.")]
        [SerializeField, Min(0f)] private float _damage = 20f;

        private Transform _player;
        private PlayerStats _stats;

        private void Awake()
        {
            var player = GameObject.FindWithTag(PlayerTag);
            _player = player.transform;
            _stats = player.GetComponent<PlayerStats>();
        }

        private void OnEnable() => CombatEvents.ReloadStarted += OnReloadStarted;
        private void OnDisable() => CombatEvents.ReloadStarted -= OnReloadStarted;

        private void OnReloadStarted(float duration)
        {
            Vector2 center = _player.position;
            float damage = _damage * (_stats != null ? _stats.Multiplier(StatType.Damage) : 1f);

            Physics2D.OverlapCircle(center, _radius, ContactFilter2D.noFilter, Hits);
            foreach (var hit in Hits)
            {
                if (hit.Entity() == _player || hit.CompareTag(PlayerTag)) continue;
                if (hit.TryGetComponent(out IDamageable target)) target.TakeDamage(damage);
            }
            Hits.Clear();

            CombatEvents.RaiseExplosion(center, _radius); // reuses the blast VFX + sound
        }
    }
}

using System.Collections.Generic;
using NeonCaliber.Combat;
using NeonCaliber.Core;
using NeonCaliber.Player;
using NeonCaliber.Upgrades;
using NeonCaliber.Utilities;
using UnityEngine;

namespace NeonCaliber.Summons
{
    /// <summary>One orbiting blade: damages enemies it touches, at most once per enemy per cooldown.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class OrbitalBlade : MonoBehaviour
    {
        private const string PlayerTag = "Player";

        [Tooltip("Base damage; scaled by the player's Damage upgrades.")]
        [SerializeField, Min(0f)] private float _damage = 8f;
        [SerializeField, Min(0.05f)] private float _hitCooldown = 0.5f;

        private readonly Dictionary<Transform, float> _nextHit = new Dictionary<Transform, float>();
        private Transform _player;
        private PlayerStats _stats;

        public Rigidbody2D Body { get; private set; }

        private void Awake()
        {
            Body = GetComponent<Rigidbody2D>();
            var player = GameObject.FindWithTag(PlayerTag);
            _player = player.transform;
            _stats = player.GetComponent<PlayerStats>();
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!SummonTargeting.IsEnemy(other)) return;
            Transform entity = other.Entity();
            if (_nextHit.TryGetValue(entity, out float next) && Time.time < next) return;
            _nextHit[entity] = Time.time + _hitCooldown;

            float damage = _damage * (_stats != null ? _stats.Multiplier(StatType.Damage) : 1f);
            if (!entity.TryGetComponent(out IDamageable target)) return;
            target.TakeDamage(damage);

            Vector2 direction = ((Vector2)(entity.position - _player.position)).normalized;
            CombatEvents.RaisePlayerProjectileHit(new ProjectileHit(
                transform.position, direction, 10f, damage, SummonLink.HitGeneration, entity, _player));
        }
    }
}

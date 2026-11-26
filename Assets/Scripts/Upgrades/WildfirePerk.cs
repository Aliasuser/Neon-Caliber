using NeonCaliber.Combat;
using NeonCaliber.Core;
using NeonCaliber.Player;
using UnityEngine;

namespace NeonCaliber.Upgrades
{
    /// <summary>Synergy perk: secondary hits (Splinter shards, Bullet Ring, summons) also ignite.</summary>
    public class WildfirePerk : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _tickDamage = 3f;
        [SerializeField, Min(0.05f)] private float _tickInterval = 0.5f;
        [SerializeField, Min(0.1f)] private float _duration = 2f;

        private PlayerStats _stats;

        private void Awake() => _stats = GameObject.FindWithTag("Player").GetComponent<PlayerStats>();
        private float DamageMultiplier => _stats != null ? _stats.Multiplier(StatType.Damage) : 1f;

        private void OnEnable() => CombatEvents.PlayerProjectileHit += OnHit;
        private void OnDisable() => CombatEvents.PlayerProjectileHit -= OnHit;

        // Generation 0 is already handled by Ignite.
        private void OnHit(ProjectileHit hit)
        {
            if (hit.Generation > 0) IgnitePerk.Apply(hit.Target, _tickDamage * DamageMultiplier, _tickInterval, _duration);
        }
    }
}

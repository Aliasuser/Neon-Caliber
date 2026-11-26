using NeonCaliber.Combat;
using NeonCaliber.Core;
using UnityEngine;

namespace NeonCaliber.Upgrades
{
    /// <summary>Synergy perk: secondary hits (Splinter shards, Bullet Ring, summons) also ignite.</summary>
    public class WildfirePerk : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _tickDamage = 3f;
        [SerializeField, Min(0.05f)] private float _tickInterval = 0.5f;
        [SerializeField, Min(0.1f)] private float _duration = 2f;

        private void OnEnable() => CombatEvents.PlayerProjectileHit += OnHit;
        private void OnDisable() => CombatEvents.PlayerProjectileHit -= OnHit;

        // Generation 0 is already handled by Ignite.
        private void OnHit(ProjectileHit hit)
        {
            if (hit.Generation > 0) IgnitePerk.Apply(hit.Target, _tickDamage, _tickInterval, _duration);
        }
    }
}

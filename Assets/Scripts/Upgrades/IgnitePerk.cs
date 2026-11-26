using NeonCaliber.Combat;
using NeonCaliber.Core;
using NeonCaliber.Player;
using UnityEngine;

namespace NeonCaliber.Upgrades
{
    /// <summary>Perk: player bullet hits set the target on fire (BurnEffect). Burn scales with Damage upgrades.</summary>
    public class IgnitePerk : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _tickDamage = 3f;
        [SerializeField, Min(0.05f)] private float _tickInterval = 0.5f;
        [SerializeField, Min(0.1f)] private float _duration = 2f;

        private PlayerStats _stats;

        private void Awake() => _stats = GameObject.FindWithTag("Player").GetComponent<PlayerStats>();
        private float DamageMultiplier => _stats != null ? _stats.Multiplier(StatType.Damage) : 1f;

        private void OnEnable() => CombatEvents.PlayerProjectileHit += OnHit;
        private void OnDisable() => CombatEvents.PlayerProjectileHit -= OnHit;

        // Weapon hits only (Generation 0) — summons ignite once Linked Systems makes their hits count.
        private void OnHit(ProjectileHit hit) { if (hit.Generation == 0) Ignite(hit.Target); }

        /// <summary>Also used by other perks (e.g. Flashpoint) to spread fire.</summary>
        public static void Apply(Transform target, float tickDamage, float interval, float duration)
        {
            if (target == null || !target.TryGetComponent(out Health _)) return;
            if (!target.TryGetComponent(out BurnEffect burn)) burn = target.gameObject.AddComponent<BurnEffect>();
            burn.Apply(tickDamage, interval, duration);
        }

        private void Ignite(Transform target) => Apply(target, _tickDamage * DamageMultiplier, _tickInterval, _duration);
    }
}

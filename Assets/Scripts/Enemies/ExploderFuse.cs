using System.Collections.Generic;
using NeonCaliber.Combat;
using NeonCaliber.Core;
using NeonCaliber.Utilities;
using UnityEngine;

namespace NeonCaliber.Enemies
{
    /// <summary>
    /// Near the player: stops, blinks (telegraph), then explodes, damaging everything in range.
    /// Self-detonation gives no XP; killing it first does (normal EnemyDeath path).
    /// </summary>
    public class ExploderFuse : MonoBehaviour
    {
        private const string PlayerTag = "Player";
        private static readonly List<Collider2D> Hits = new List<Collider2D>(32);

        [SerializeField] private ExplosionData _explosion;
        [SerializeField] private EnemyChaser _chaser;
        [SerializeField] private Health _health;
        [SerializeField] private EnemyDeath _death;
        [SerializeField] private SpriteRenderer _sprite;
        [SerializeField] private Color _warningColor = new Color32(0xFF, 0x2A, 0x85, 0xFF); // Neon Magenta
        [SerializeField, Min(0.02f)] private float _blinkInterval = 0.08f;

        private Color _baseColor;
        private float _detonateTime = -1f;

        public bool IsArmed => _detonateTime >= 0f;

        private void Awake() => _baseColor = _sprite.color;

        private void OnEnable()
        {
            _detonateTime = -1f;
            _sprite.color = _baseColor;
        }

        private void Update()
        {
            if (_health.IsDead || _chaser.Target == null) return;

            if (!IsArmed)
            {
                float range = _explosion.TriggerRange;
                if (((Vector2)(_chaser.Target.position - transform.position)).sqrMagnitude <= range * range) Arm();
                return;
            }

            bool warn = Mathf.FloorToInt((_detonateTime - Time.time) / _blinkInterval) % 2 == 0;
            _sprite.color = warn ? _warningColor : _baseColor;

            if (Time.time >= _detonateTime) Explode();
        }

        private void Arm()
        {
            _detonateTime = Time.time + _explosion.FuseTime;
            _chaser.Halted = true;
        }

        private void Explode()
        {
            Vector2 center = transform.position;
            Physics2D.OverlapCircle(center, _explosion.Radius, ContactFilter2D.noFilter, Hits);

            foreach (var hit in Hits)
            {
                if (hit.Entity() == transform) continue;
                if (!hit.TryGetComponent(out IDamageable target)) continue;
                target.TakeDamage(hit.CompareTag(PlayerTag) ? _explosion.PlayerDamage : _explosion.EnemyDamage);
            }
            Hits.Clear();

            CombatEvents.RaiseExplosion(center, _explosion.Radius);
            _sprite.color = _baseColor;
            _death.RemoveWithoutReward();
        }
    }
}

using System;
using UnityEngine;

namespace NeonCaliber.Combat
{
    /// <summary>Hit points for anything that can be damaged. Raises events; does not decide what death looks like.</summary>
    public class Health : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float _maxHealth = 50f;
        [Tooltip("Seconds of invulnerability after taking damage (0 = none).")]
        [SerializeField, Min(0f)] private float _invulnerableAfterHit;

        private float _invulnerableUntil;

        /// <summary>(damage taken, health remaining).</summary>
        public event Action<float, float> Damaged;
        /// <summary>(current, max) after any change: damage, max increase, reset.</summary>
        public event Action<float, float> Changed;
        public event Action Died;

        public float Max => _maxHealth;
        public float Current { get; private set; }
        public bool IsDead => Current <= 0f;
        public bool IsInvulnerable => Time.time < _invulnerableUntil;

        private void Awake() => Current = _maxHealth;

        /// <summary>Set a new max (e.g. from ScriptableObject data) and refill.</summary>
        public void Initialize(float maxHealth)
        {
            _maxHealth = Mathf.Max(1f, maxHealth);
            ResetHealth();
        }

        /// <summary>Refill to max. Call when respawning or reusing from a pool.</summary>
        public void ResetHealth()
        {
            Current = _maxHealth;
            _invulnerableUntil = 0f;
            Changed?.Invoke(Current, _maxHealth);
        }

        /// <summary>Raise max health and heal by the same amount (e.g. a max-heart upgrade).</summary>
        public void IncreaseMax(float amount)
        {
            if (amount <= 0f || IsDead) return;
            _maxHealth += amount;
            Current += amount;
            Changed?.Invoke(Current, _maxHealth);
        }

        public void TakeDamage(float amount)
        {
            if (IsDead || IsInvulnerable || amount <= 0f) return;

            Current = Mathf.Max(0f, Current - amount);
            if (!IsDead && _invulnerableAfterHit > 0f) _invulnerableUntil = Time.time + _invulnerableAfterHit;

            Damaged?.Invoke(amount, Current);
            Changed?.Invoke(Current, _maxHealth);
            if (IsDead) Died?.Invoke();
        }
    }
}

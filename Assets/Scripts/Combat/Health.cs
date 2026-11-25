using System;
using UnityEngine;

namespace NeonCaliber.Combat
{
    /// <summary>Hit points for anything that can be damaged. Raises events; does not decide what death looks like.</summary>
    public class Health : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float _maxHealth = 50f;

        /// <summary>(damage taken, health remaining).</summary>
        public event Action<float, float> Damaged;
        public event Action Died;

        public float Max => _maxHealth;
        public float Current { get; private set; }
        public bool IsDead => Current <= 0f;

        private void Awake() => Current = _maxHealth;

        /// <summary>Set a new max (e.g. from ScriptableObject data) and refill.</summary>
        public void Initialize(float maxHealth)
        {
            _maxHealth = Mathf.Max(1f, maxHealth);
            ResetHealth();
        }

        /// <summary>Refill to max. Call when respawning or reusing from a pool.</summary>
        public void ResetHealth() => Current = _maxHealth;

        public void TakeDamage(float amount)
        {
            if (IsDead || amount <= 0f) return;

            Current = Mathf.Max(0f, Current - amount);
            Damaged?.Invoke(amount, Current);
            if (IsDead) Died?.Invoke();
        }
    }
}

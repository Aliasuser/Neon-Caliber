using NeonCaliber.Core;
using UnityEngine;

namespace NeonCaliber.Combat
{
    /// <summary>
    /// Damage-over-time status. Added at runtime by perks; re-applying refreshes the duration.
    /// If the owner dies while burning, raises CombatEvents.BurningEnemyDied.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class BurnEffect : MonoBehaviour
    {
        private Health _health;
        private float _tickDamage;
        private float _interval;
        private float _endTime;
        private float _nextTick;

        public bool IsBurning { get; private set; }

        private void Awake() => _health = GetComponent<Health>();

        private void OnEnable()
        {
            IsBurning = false; // pooled enemies come back clean
            _health.Died += OnDied;
        }

        // Don't clear IsBurning here: on death the pool may disable us before OnDied runs.
        private void OnDisable() => _health.Died -= OnDied;

        public void Apply(float tickDamage, float interval, float duration)
        {
            _tickDamage = Mathf.Max(_tickDamage * (IsBurning ? 1f : 0f), tickDamage); // keep the stronger burn
            _interval = Mathf.Max(0.05f, interval);
            _endTime = Mathf.Max(_endTime, Time.time + duration);
            if (IsBurning) return;

            IsBurning = true;
            _nextTick = Time.time + _interval;
        }

        private void Update()
        {
            if (!IsBurning) return;

            if (Time.time >= _nextTick)
            {
                _nextTick += _interval;
                _health.TakeDamage(_tickDamage);
            }
            if (Time.time >= _endTime) IsBurning = false;
        }

        private void OnDied()
        {
            if (IsBurning) CombatEvents.RaiseBurningEnemyDied(transform.position);
            IsBurning = false;
        }
    }
}

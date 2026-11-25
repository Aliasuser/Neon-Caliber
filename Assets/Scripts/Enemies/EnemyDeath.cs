using System;
using NeonCaliber.Combat;
using UnityEngine;

namespace NeonCaliber.Enemies
{
    /// <summary>Removes the enemy when its Health runs out: back to its pool if spawned, else deactivated.</summary>
    public class EnemyDeath : MonoBehaviour
    {
        [SerializeField] private Health _health;

        private Action<EnemyDeath> _release;

        /// <summary>Set by the spawner that owns this instance's pool.</summary>
        public void SetReleaseAction(Action<EnemyDeath> release) => _release = release;

        private void OnEnable() => _health.Died += OnDied;
        private void OnDisable() => _health.Died -= OnDied;

        private void OnDied()
        {
            if (_release != null) _release(this);
            else gameObject.SetActive(false);
        }
    }
}

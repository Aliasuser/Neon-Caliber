using System;
using NeonCaliber.Combat;
using NeonCaliber.Core;
using UnityEngine;

namespace NeonCaliber.Enemies
{
    /// <summary>
    /// On death: announces the kill on CombatEvents, then returns to its pool if spawned, else deactivates.
    /// </summary>
    public class EnemyDeath : MonoBehaviour
    {
        [SerializeField] private Health _health;
        [SerializeField] private EnemyData _data;

        private Action<EnemyDeath> _release;

        /// <summary>Set by the spawner that owns this instance's pool.</summary>
        public void SetReleaseAction(Action<EnemyDeath> release) => _release = release;

        private void OnEnable() => _health.Died += OnDied;
        private void OnDisable() => _health.Died -= OnDied;

        private void OnDied()
        {
            CombatEvents.RaiseEnemyKilled(transform.position, _data != null ? _data.XpValue : 0);
            Remove();
        }

        /// <summary>Remove without announcing a kill (no XP), e.g. after self-detonating.</summary>
        public void RemoveWithoutReward() => Remove();

        private void Remove()
        {
            if (_release != null) _release(this);
            else gameObject.SetActive(false);
        }
    }
}
